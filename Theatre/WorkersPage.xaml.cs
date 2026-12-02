using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Theatre
{
    public partial class WorkersPage : Page
    {
        public WorkersPage()
        {
            InitializeComponent();
            LoadWorkers();
        }

        private void LoadWorkers()
        {
            var context = TheatreEntities.GetContext();
            var workers = context.TheaterWorkers.Include(w => w.JobTitle).ToList();
            WorkersListView.ItemsSource = workers;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddEditWorkerWindow window = new AddEditWorkerWindow();
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true) LoadWorkers();
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersListView.SelectedItem is TheaterWorkers selectedWorker)
            {
                AddEditWorkerWindow window = new AddEditWorkerWindow(selectedWorker);
                window.Owner = Application.Current.MainWindow;
                if (window.ShowDialog() == true) LoadWorkers();
            }
            else MessageBox.Show("Выберите сотрудника!");
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersListView.SelectedItem is TheaterWorkers selectedWorker)
            {
                var context = TheatreEntities.GetContext();

                var roles = context.TroupeOfThePlay.Include(t => t.Plays).Where(t => t.ActorID == selectedWorker.ID).ToList();
                if (roles.Count > 0)
                {
                    string playsList = string.Join(", ", roles.Select(r => r.Plays.PlayName).Distinct());
                    MessageBox.Show($"Нельзя удалить сотрудника! Он играет в спектаклях: {playsList}", "Ошибка");
                    return;
                }

                var result = MessageBox.Show($"Удалить сотрудника {selectedWorker.FullName}?", "Удаление", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    var workerToDelete = context.TheaterWorkers.FirstOrDefault(w => w.ID == selectedWorker.ID);
                    if (workerToDelete != null)
                    {
                        context.TheaterWorkers.Remove(workerToDelete);
                        context.SaveChanges();
                    }
                    LoadWorkers();
                }
            }
            else MessageBox.Show("Выберите сотрудника для удаления!");
        }
    }
}