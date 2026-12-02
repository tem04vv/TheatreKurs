using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace Theatre
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private TheaterRepertoire _currentRepertoire;

        // добавление
        public AddEditPage()
        {
            InitializeComponent();

            AddEditTextBlock.Text = "Добавление сеанса";

            LoadPlays();
        }

        // редактирование
        public AddEditPage(TheaterRepertoire repertoire)
        {
            InitializeComponent();

            _currentRepertoire = repertoire;
            AddEditTextBlock.Text = "Редактирование сеанса";

            LoadPlays();

            // подгрузка данных
            PlaysCB.SelectedItem = _currentRepertoire.Plays;
            DateTimePC.SelectedDate = _currentRepertoire.DayTime;
            TimeTB.Text = _currentRepertoire.DayTime.ToString("HH:mm");
        }
        private void LoadPlays()
        {
            var plays = TheatreEntities.GetContext().Plays.ToList();
            PlaysCB.ItemsSource = plays;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedPlay = PlaysCB.SelectedItem as Plays;
            if (selectedPlay == null)
            {
                MessageBox.Show("Выберите спектакль!");
                return;
            }

            if (DateTimePC.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!");
                return;
            }

            DateTime fullDateTime;
            try
            {
                DateTime date = DateTimePC.SelectedDate.Value.Date;
                TimeSpan time = TimeSpan.ParseExact(TimeTB.Text, @"hh\:mm", null);
                fullDateTime = date + time;
            }
            catch
            {
                MessageBox.Show("Неверный формат времени! Введите в формате 19:00");
                return;
            }

            DateTime endDateTimePlay = fullDateTime.AddMinutes((double)selectedPlay.DurationInMinutes);

            var context = TheatreEntities.GetContext();

            var tourConflict = context.TourPlays
                .Include(tp => tp.TourShedule)
                .Where(tp => tp.PlayID == selectedPlay.ID)
                .Select(tp => tp.TourShedule)
                .FirstOrDefault(t => t.StartDate <= fullDateTime.Date && t.EndDate >= fullDateTime.Date);

            if (tourConflict != null)
            {
                MessageBox.Show($"Этот спектакль на гастролях: {tourConflict.TourVenue} (с {tourConflict.StartDate:dd.MM.yyyy} по {tourConflict.EndDate:dd.MM.yyyy})!\nСеанс поставить нельзя.");
                return;
            }

            var query = context.TheaterRepertoire.Where(r => r.DayTime.Year == fullDateTime.Year && r.DayTime.Month == fullDateTime.Month);

            if (_currentRepertoire != null)
            {
                query = query.Where(r => r.ID != _currentRepertoire.ID);
            }

            var loadedPlays = query.Include(r => r.Plays).ToList();

            var sameDatePlays = loadedPlays.Where(r => r.DayTime.Date == fullDateTime.Date).ToList();

            foreach (var item in sameDatePlays)
            {
                DateTime endOldPlay = item.DayTime.AddMinutes((double)item.Plays.DurationInMinutes);

                if (fullDateTime < endOldPlay && endDateTimePlay > item.DayTime)
                {
                    MessageBox.Show($"В это время уже идет спектакль: {item.Plays.PlayName} (с {item.DayTime:HH:mm} до {endOldPlay:HH:mm})");
                    return;
                }
            }

            if (_currentRepertoire == null)
            {
                var playFromDb = context.Plays.FirstOrDefault(p => p.ID == selectedPlay.ID);
                var newRep = new TheaterRepertoire
                {
                    Plays = playFromDb,
                    DayTime = fullDateTime
                };
                context.TheaterRepertoire.Add(newRep);
            }
            else
            {
                var playFromDb = context.Plays.FirstOrDefault(p => p.ID == selectedPlay.ID);
                _currentRepertoire.Plays = playFromDb;
                _currentRepertoire.DayTime = fullDateTime;
            }

            context.SaveChanges();
            MessageBox.Show("Успешно сохранено!");
            Manager.MainFrame.GoBack();
        }

    }
}
