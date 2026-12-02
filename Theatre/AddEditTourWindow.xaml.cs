using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace Theatre
{
    public partial class AddEditTourWindow : Window
    {
        private TourShedule _currentTour;

        public AddEditTourWindow()
        {
            InitializeComponent();
            LoadPlays();
            Title = "Добавление гастролей";
        }

        public AddEditTourWindow(TourShedule tour)
        {
            InitializeComponent();
            LoadPlays();
            _currentTour = tour;
            Title = "Редактирование гастролей";

            NameTB.Text = tour.NameOfTheTour;
            VenueTB.Text = tour.TourVenue;
            StartDateDP.SelectedDate = tour.StartDate;
            EndDateDP.SelectedDate = tour.EndDate;

            var context = TheatreEntities.GetContext();
            var existingIds = context.TourPlays.Where(tp => tp.TourID == tour.ID).Select(tp => tp.PlayID).ToList();

            foreach (var item in PlaysLB.Items)
            {
                var play = item as Plays;
                if (play != null && existingIds.Contains(play.ID))
                {
                    PlaysLB.SelectedItems.Add(play);
                }
            }
        }

        private void LoadPlays()
        {
            var context = TheatreEntities.GetContext();
            PlaysLB.ItemsSource = context.Plays.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTB.Text)) { MessageBox.Show("Заполните название!"); return; }
            if (string.IsNullOrWhiteSpace(VenueTB.Text)) { MessageBox.Show("Заполните место проведения!"); return; }
            if (PlaysLB.SelectedItems.Count == 0) { MessageBox.Show("Выберите хотя бы один спектакль!"); return; }
            if (StartDateDP.SelectedDate == null) { MessageBox.Show("Выберите дату начала!"); return; }
            if (EndDateDP.SelectedDate == null) { MessageBox.Show("Выберите дату окончания!"); return; }

            if (StartDateDP.SelectedDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Нельзя планировать гастроли на прошедшие даты!");
                return;
            }
            if (StartDateDP.SelectedDate >= EndDateDP.SelectedDate)
            {
                MessageBox.Show("Дата окончания должна быть строго позже даты начала (минимум на 1 день)!");
                return;
            }


            var contextCheck = TheatreEntities.GetContext();
            int currentId = _currentTour != null ? _currentTour.ID : 0;

            foreach (Plays selectedPlay in PlaysLB.SelectedItems)
            {
                var conflict = contextCheck.TourPlays
                    .Include(tp => tp.TourShedule)
                    .Where(tp => tp.PlayID == selectedPlay.ID && tp.TourID != currentId)
                    .Select(tp => tp.TourShedule)
                    .FirstOrDefault(t => t.StartDate <= EndDateDP.SelectedDate && t.EndDate >= StartDateDP.SelectedDate);

                if (conflict != null)
                {
                    MessageBox.Show($"Спектакль '{selectedPlay.PlayName}' уже на гастролях в этот период: {conflict.TourVenue} ({conflict.StartDate:dd.MM.yyyy} - {conflict.EndDate:dd.MM.yyyy})");
                    return;
                }
            }

            try
            {
                var context = TheatreEntities.GetContext();

                if (_currentTour == null) // Добавление
                {
                    var newTour = new TourShedule
                    {
                        NameOfTheTour = NameTB.Text,
                        TourVenue = VenueTB.Text,
                        StartDate = StartDateDP.SelectedDate.Value,
                        EndDate = EndDateDP.SelectedDate.Value
                    };
                    context.TourShedule.Add(newTour);
                    context.SaveChanges();

                    foreach (Plays selectedPlay in PlaysLB.SelectedItems)
                    {
                        var link = new TourPlays { TourID = newTour.ID, PlayID = selectedPlay.ID };
                        context.TourPlays.Add(link);
                    }
                }
                else // Редактирование
                {
                    var tourToUpdate = context.TourShedule.FirstOrDefault(t => t.ID == _currentTour.ID);
                    if (tourToUpdate != null)
                    {
                        tourToUpdate.NameOfTheTour = NameTB.Text;
                        tourToUpdate.TourVenue = VenueTB.Text;
                        tourToUpdate.StartDate = StartDateDP.SelectedDate.Value;
                        tourToUpdate.EndDate = EndDateDP.SelectedDate.Value;

                        var oldLinks = context.TourPlays.Where(tp => tp.TourID == tourToUpdate.ID).ToList();
                        context.TourPlays.RemoveRange(oldLinks);

                        foreach (Plays selectedPlay in PlaysLB.SelectedItems)
                        {
                            var link = new TourPlays { TourID = tourToUpdate.ID, PlayID = selectedPlay.ID };
                            context.TourPlays.Add(link);
                        }
                    }
                }
                context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}