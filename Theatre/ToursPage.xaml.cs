using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;

namespace Theatre
{
    public partial class ToursPage : Page
    {
        public ToursPage()
        {
            InitializeComponent();
            LoadTours();
        }

        private void LoadTours()
        {
            var context = TheatreEntities.GetContext();
            var tours = context.TourShedule.Include(t => t.Plays).ToList();
            ToursListView.ItemsSource = tours;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddEditTourWindow window = new AddEditTourWindow();
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true)
            {
                LoadTours();
            }
        }
        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ToursListView.SelectedItem is TourShedule selectedTour)
            {
                AddEditTourWindow window = new AddEditTourWindow(selectedTour);
                window.Owner = Application.Current.MainWindow;
                if (window.ShowDialog() == true) LoadTours();
            }
            else MessageBox.Show("Выберите гастроли!");
        }
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ToursListView.SelectedItem is TourShedule selectedTour)
            {
                var result = MessageBox.Show($"Удалить гастроли '{selectedTour.NameOfTheTour}'?", "Удаление", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    var context = TheatreEntities.GetContext();
                    var tourToDelete = context.TourShedule.FirstOrDefault(t => t.ID == selectedTour.ID);
                    if (tourToDelete != null)
                    {
                        context.TourShedule.Remove(tourToDelete);
                        context.SaveChanges();
                    }
                    LoadTours();
                }
            }
            else
            {
                MessageBox.Show("Выберите гастроли для удаления!");
            }
        }
    }
}