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
    public partial class PlaysManagement : Page
    {
        public PlaysManagement()
        {
            InitializeComponent();
            LoadPlays();
        }

        private void LoadPlays()
        {
            var context = TheatreEntities.GetContext();
            var plays = context.Plays.Include(p => p.Genre).Include(p => p.Type).ToList();
            PlaysListView.ItemsSource = plays;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddEditPlayWindow window = new AddEditPlayWindow();
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true)
            {
                LoadPlays();
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PlaysListView.SelectedItem is Plays selectedPlay)
            {
                AddEditPlayWindow window = new AddEditPlayWindow(selectedPlay);
                window.Owner = Application.Current.MainWindow;
                if (window.ShowDialog() == true) LoadPlays();
            }
            else MessageBox.Show("Выберите спектакль!");
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(PlaysListView.SelectedItem is Plays selectedPlay))
            {
                MessageBox.Show("Выберите спектакль для удаления!");
                return;
            }

            var context = TheatreEntities.GetContext();

            int repertoireCount = context.TheaterRepertoire.Count(r => r.PlayID == selectedPlay.ID);
            int toursCount = context.TourShedule.Count(t => t.PlayID == selectedPlay.ID);
            int troupeCount = context.TroupeOfThePlay.Count(t => t.PlayID == selectedPlay.ID);

            string warning = $"Удалить спектакль '{selectedPlay.PlayName}'?";
            if (repertoireCount + toursCount + troupeCount > 0)
            {
                warning += $"\n\nВместе с ним будут удалены:\n" +
                           $"— сеансов: {repertoireCount}\n" +
                           $"— гастролей: {toursCount}\n" +
                           $"— ролей в труппе: {troupeCount}";
            }

            var result = MessageBox.Show(warning, "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                var repertoire = context.TheaterRepertoire
                    .Where(r => r.PlayID == selectedPlay.ID)
                    .ToList();
                if (repertoire.Count > 0)
                    context.TheaterRepertoire.RemoveRange(repertoire);

                var tours = context.TourShedule
                    .Where(t => t.PlayID == selectedPlay.ID)
                    .ToList();
                if (tours.Count > 0)
                    context.TourShedule.RemoveRange(tours);

                var troupe = context.TroupeOfThePlay
                    .Where(t => t.PlayID == selectedPlay.ID)
                    .ToList();
                if (troupe.Count > 0)
                    context.TroupeOfThePlay.RemoveRange(troupe);

                var playToDelete = context.Plays.FirstOrDefault(p => p.ID == selectedPlay.ID);
                if (playToDelete != null)
                    context.Plays.Remove(playToDelete);

                context.SaveChanges();
                LoadPlays();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить спектакль.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}