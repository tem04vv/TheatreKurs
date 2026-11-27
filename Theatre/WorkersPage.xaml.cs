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

            if (window.ShowDialog() == true)
            {
                LoadWorkers();
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersListView.SelectedItem is TheaterWorkers selectedWorker)
            {
                AddEditWorkerWindow window = new AddEditWorkerWindow(selectedWorker);
                window.Owner = Application.Current.MainWindow;
                if (window.ShowDialog() == true) LoadWorkers();
            }
            else
                MessageBox.Show("Выберите сотрудника!");
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersListView.SelectedItem is TheaterWorkers selectedWorker)
            {
                var result = MessageBox.Show(
                    $"Удалить сотрудника {selectedWorker.FullName}?",
                    "Удаление",
                    MessageBoxButton.YesNo);
                if (result != MessageBoxResult.Yes) return;

                var context = TheatreEntities.GetContext();

                try
                {
                    var roles = context.TroupeOfThePlay
                        .Where(t => t.ActorID == selectedWorker.ID)
                        .ToList();

                    if (roles.Count > 0)
                    {
                        context.TroupeOfThePlay.RemoveRange(roles);
                    }

                    var workerToDelete = context.TheaterWorkers
                        .FirstOrDefault(w => w.ID == selectedWorker.ID);

                    if (workerToDelete != null)
                    {
                        context.TheaterWorkers.Remove(workerToDelete);
                    }

                    context.SaveChanges();
                    LoadWorkers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Не удалось удалить сотрудника. Возможно, есть связанные записи.\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления!");
            }
        }
    }
}