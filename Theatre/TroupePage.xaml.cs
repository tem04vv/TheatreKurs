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
    public partial class TroupePage : Page
    {
        private int _playId;

        public TroupePage(int playId)
        {
            InitializeComponent();
            _playId = playId;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var context = TheatreEntities.GetContext();

            var play = context.Plays.FirstOrDefault(p => p.ID == _playId);
            if (play != null)
                PlayNameTB.Text = "Актеры спектакля: " + play.PlayName;

            TroupeListView.ItemsSource = context.TroupeOfThePlay
                .Include(t => t.TheaterWorkers)
                .Where(t => t.PlayID == _playId)
                .ToList();

            ActorCB.ItemsSource = context.TheaterWorkers
                .Where(w => w.JobTitleCode == 1 || w.JobTitleCode == 2)
                .ToList();
        }

        private void AddRole_Click(object sender, RoutedEventArgs e)
        {
            if (ActorCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите актера!");
                return;
            }
            if (string.IsNullOrWhiteSpace(RoleTB.Text))
            {
                MessageBox.Show("Введите роль!");
                return;
            }

            var selectedActor = ActorCB.SelectedItem as TheaterWorkers;
            string roleText = RoleTB.Text.Trim();

            try
            {
                var context = TheatreEntities.GetContext();

                // Проверка дубля: тот же актёр на ту же роль в этом спектакле
                bool duplicate = context.TroupeOfThePlay.Any(t =>
                    t.PlayID == _playId &&
                    t.ActorID == selectedActor.ID &&
                    t.Role == roleText);

                if (duplicate)
                {
                    MessageBox.Show(
                        $"У актёра {selectedActor.FullName} уже есть роль \"{roleText}\" в этом спектакле!",
                        "Дубликат",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var newRole = new TroupeOfThePlay
                {
                    PlayID = _playId,
                    ActorID = selectedActor.ID,
                    Role = roleText
                };

                context.TroupeOfThePlay.Add(newRole);
                context.SaveChanges();

                RoleTB.Text = "";
                ActorCB.SelectedIndex = -1;
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void DeleteRole_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var roleToDelete = button.DataContext as TroupeOfThePlay;

            if (roleToDelete != null)
            {
                var result = MessageBox.Show("Удалить эту роль?", "Удаление", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    var context = TheatreEntities.GetContext();
                    var item = context.TroupeOfThePlay.FirstOrDefault(t => t.ID == roleToDelete.ID);
                    if (item != null)
                    {
                        context.TroupeOfThePlay.Remove(item);
                        context.SaveChanges();
                        LoadData();
                    }
                }
            }
        }
    }
}