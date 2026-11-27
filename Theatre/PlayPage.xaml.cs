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
    /// <summary>
    /// Логика взаимодействия для PlayPage.xaml
    /// </summary>
    public partial class PlayPage : Page
    {
        private List<TheaterRepertoire> _filteredTheaterRepertoire;
        private int pageSize = 10;
        private int currentPage;
        private int TBTotalEntries;
        public PlayPage()
        {
            InitializeComponent();

            var repertoire = TheatreEntities.GetContext().TheaterRepertoire
                .Include(p => p.Plays)
                .Include(p => p.Plays.Genre)
                .Include(p => p.Plays.Type).
                ToList();

            SortComboBox.SelectedIndex = 0;
            FilterComboBox.SelectedIndex = 0;
            UpdateRepertoire();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            SortComboBox.SelectedIndex = 0;
            FilterComboBox.SelectedIndex = 0;

            UpdateRepertoire();
        }

        private void UpdateRepertoire()
        {
            var repertoire = TheatreEntities.GetContext().TheaterRepertoire
                .Include(p => p.Plays)
                .ToList();

            TBTotalEntries = repertoire.Count;

            // поиск
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                repertoire = repertoire.Where(p => p.Plays.PlayName.ToLower().Contains(SearchTextBox.Text.ToLower())).ToList();
            }

            // сортировка
            if (SortComboBox.SelectedIndex == 1)
            {
                repertoire = repertoire.OrderByDescending(d => d.DayTime).ToList();
            }
            if (SortComboBox.SelectedIndex == 2)
            {
                repertoire = repertoire.OrderBy(d => d.DayTime).ToList();
            }

            // фильтрация
            if (FilterComboBox.SelectedIndex == 1)
            {
                repertoire = repertoire.Where(t => t.Plays.Genre.GenreName == "трагедия").ToList();
            }
            if (FilterComboBox.SelectedIndex == 2)
            {
                repertoire = repertoire.Where(t => t.Plays.Genre.GenreName == "комедия").ToList();
            }
            if (FilterComboBox.SelectedIndex == 3)
            {
                repertoire = repertoire.Where(t => t.Plays.Genre.GenreName == "драма").ToList();
            }
            if (FilterComboBox.SelectedIndex == 4)
            {
                repertoire = repertoire.Where(t => t.Plays.Genre.GenreName == "музыкальная комедия").ToList();
            }
            if (FilterComboBox.SelectedIndex == 5)
            {
                repertoire = repertoire.Where(t => t.Plays.Genre.GenreName == "оперетта").ToList();
            }

            PlaysListView.ItemsSource = repertoire;

            _filteredTheaterRepertoire = repertoire;
            currentPage = 1;
            ChangePage();
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateRepertoire();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateRepertoire();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateRepertoire();
        }

        private void ChangePage()
        {
            PageListBox.Items.Clear();

            int totalPages = (_filteredTheaterRepertoire.Count + pageSize - 1) / pageSize;

            for (int i = 1; i <= totalPages; i++)
            {
                PageListBox.Items.Add(i);
            }

            PageListBox.SelectedItem = currentPage;

            var playsPage = _filteredTheaterRepertoire.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            PlaysListView.ItemsSource = playsPage;

            int viewedRecords = currentPage * pageSize;

            if (viewedRecords > _filteredTheaterRepertoire.Count)
            {
                viewedRecords = _filteredTheaterRepertoire.Count;
            }

            NumRecordsTextBlock.Text = $"{viewedRecords} из {TBTotalEntries}";
        }
        private void LeftDirButton_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (_filteredTheaterRepertoire.Count + pageSize - 1) / pageSize;
            if (currentPage > 1)
            {
                currentPage--;
                ChangePage();
            }
        }
        private void RightDirButton_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (_filteredTheaterRepertoire.Count + pageSize - 1) / pageSize;
            if (currentPage < totalPages)
            {
                currentPage++;
                ChangePage();
            }
        }

        private void PageListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PageListBox.SelectedItem is int page && page != currentPage)
            {
                currentPage = page;
                ChangePage();
            }
        }
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PlaysListView.SelectedItem is TheaterRepertoire selectedItem)
            {
                Manager.MainFrame.Navigate(new AddEditPage(selectedItem));
            }
            else
            {
                MessageBox.Show("Выберите сеанс для редактирования!");
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PlaysListView.SelectedItem is TheaterRepertoire selectedItem)
            {
                var result = MessageBox.Show("Удалить этот сеанс?", "Удаление", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    var context = TheatreEntities.GetContext();
                    context.TheaterRepertoire.Remove(selectedItem);
                    context.SaveChanges();
                    UpdateRepertoire();
                }
            }
            else
            {
                MessageBox.Show("Выберите сеанс для удаления!");
            }
        }


        private void PlaysListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (PlaysListView.SelectedItem == null)
            {
                e.Handled = true;
            }
        }

        private void AllWorkersBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new WorkersPage());
        }

        private void ToursBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ToursPage());
        }


        private void AssignActors_Click(object sender, RoutedEventArgs e)
        {
            if (PlaysListView.SelectedItem is TheaterRepertoire selectedPlay)
            {
                Manager.MainFrame.Navigate(new TroupePage(selectedPlay.PlayID));
            }
        }
        private void PlaysManagementBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new PlaysManagement());
        }
    }
}
