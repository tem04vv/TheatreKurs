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
using System.Windows.Shapes;

namespace Theatre
{
    public partial class AddEditTourWindow : Window
    {
        private TourShedule _currentTour;

        public AddEditTourWindow() // Добавление
        {
            InitializeComponent();
            LoadPlays();
            Title = "Добавление гастролей";
        }

        public AddEditTourWindow(TourShedule tour) // Редактирование
        {
            InitializeComponent();
            LoadPlays();
            _currentTour = tour;
            Title = "Редактирование гастролей";

            NameTB.Text = tour.NameOfTheTour;
            VenueTB.Text = tour.TourVenue;
            StartDateDP.SelectedDate = tour.StartDate;
            EndDateDP.SelectedDate = tour.EndDate;
            PlaysCB.SelectedValue = tour.PlayID;
            PlaysCB.SelectedValuePath = "ID";
        }

        private void LoadPlays()
        {
            var context = TheatreEntities.GetContext();
            PlaysCB.ItemsSource = context.Plays.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTB.Text))
            {
                MessageBox.Show("Заполните название!");
                return;
            }
            if (string.IsNullOrWhiteSpace(VenueTB.Text))
            {
                MessageBox.Show("Заполните место проведения!");
                return;
            }

            if (PlaysCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите спектакль!");
                return;
            }

            if (StartDateDP.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату начала!");
                return;
            }
            if (EndDateDP.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату окончания!");
                return;
            }

            if (StartDateDP.SelectedDate > EndDateDP.SelectedDate)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!");
                return;
            }
            if (StartDateDP.SelectedDate.Value.Date < DateTime.Today || EndDateDP.SelectedDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Нельзя планировать гастроли на прошедшие даты!");
                return;
            }

            var selectedPlay = PlaysCB.SelectedItem as Plays;

            try
            {
                var context = TheatreEntities.GetContext();

                if (_currentTour == null) // Добавление
                {
                    var newTour = new TourShedule
                    {
                        NameOfTheTour = NameTB.Text,
                        TourVenue = VenueTB.Text,
                        PlayID = selectedPlay.ID,
                        StartDate = StartDateDP.SelectedDate.Value,
                        EndDate = EndDateDP.SelectedDate.Value
                    };
                    context.TourShedule.Add(newTour);
                }
                else // Редактирование
                {
                    var tourToUpdate = context.TourShedule.FirstOrDefault(t => t.ID == _currentTour.ID);
                    if (tourToUpdate != null)
                    {
                        tourToUpdate.NameOfTheTour = NameTB.Text;
                        tourToUpdate.TourVenue = VenueTB.Text;
                        tourToUpdate.PlayID = selectedPlay.ID;
                        tourToUpdate.StartDate = StartDateDP.SelectedDate.Value;
                        tourToUpdate.EndDate = EndDateDP.SelectedDate.Value;
                    }
                }
                context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Ошибка: " + ex.Message); 
            }
        }
    }
}
