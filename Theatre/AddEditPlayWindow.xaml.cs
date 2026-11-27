using System;
using System.Linq;
using System.Windows;

namespace Theatre
{
    public partial class AddEditPlayWindow : Window
    {
        private Plays _currentPlay;

        public AddEditPlayWindow() // Добавление
        {
            InitializeComponent();
            LoadComboBoxes();
            Title = "Добавление спектакля";
        }

        public AddEditPlayWindow(Plays play) // Редактирование
        {
            InitializeComponent();
            LoadComboBoxes();
            _currentPlay = play;
            Title = "Редактирование спектакля";

            NameTB.Text = play.PlayName;
            AuthorTB.Text = play.Author;
            DurationTB.Text = play.DurationInMinutes.ToString();
            DirectorTB.Text = play.Director;
            DesignerTB.Text = play.ProductionDesigner;
            ConductorTB.Text = play.ConductorDirector;
            GenreCB.SelectedValue = play.GenreCode;
            GenreCB.SelectedValuePath = "ID";
            TypeCB.SelectedValue = play.TypeCode;
            TypeCB.SelectedValuePath = "ID";
        }

        private void LoadComboBoxes()
        {
            var context = TheatreEntities.GetContext();
            GenreCB.ItemsSource = context.Genre.ToList();
            TypeCB.ItemsSource = context.Type.ToList();
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTB.Text))
            {
                MessageBox.Show("Заполните название!");
                return;
            }
                
            if (string.IsNullOrWhiteSpace(AuthorTB.Text))
            {
                MessageBox.Show("Заполните автора!");
                return;
            }

            if (GenreCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр!");
                return;
            }

            if (TypeCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип!");
                return;
            }

            if (string.IsNullOrWhiteSpace(DurationTB.Text))
            {
                MessageBox.Show("Введите длительность!");
                return;
            }

            if (!int.TryParse(DurationTB.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность в минутах!");
                return;
            }

            if (string.IsNullOrWhiteSpace(DirectorTB.Text))
            {
                MessageBox.Show("Заполните режиссера!");
                return;
            }

            if (string.IsNullOrWhiteSpace(DesignerTB.Text))
            {
                MessageBox.Show("Заполните художника-постановщика!");
                return;
            }

            var selectedGenre = GenreCB.SelectedItem as Genre;
            var selectedType = TypeCB.SelectedItem as Type;

            try
            {
                var context = TheatreEntities.GetContext();

                if (_currentPlay == null) // Добавление
                {
                    var newPlay = new Plays
                    {
                        PlayName = NameTB.Text,
                        Author = AuthorTB.Text,
                        GenreCode = selectedGenre.ID,
                        TypeCode = selectedType.ID,
                        DurationInMinutes = duration,
                        Director = DirectorTB.Text,
                        ProductionDesigner = string.IsNullOrWhiteSpace(DesignerTB.Text) ? "Не указан" : DesignerTB.Text,
                        ConductorDirector = ConductorTB.Text
                    };
                    context.Plays.Add(newPlay);
                }
                else // Редактирование
                {
                    var playToUpdate = context.Plays.FirstOrDefault(p => p.ID == _currentPlay.ID);
                    if (playToUpdate != null)
                    {
                        playToUpdate.PlayName = NameTB.Text;
                        playToUpdate.Author = AuthorTB.Text;
                        playToUpdate.GenreCode = selectedGenre.ID;
                        playToUpdate.TypeCode = selectedType.ID;
                        playToUpdate.DurationInMinutes = duration;
                        playToUpdate.Director = DirectorTB.Text;
                        playToUpdate.ProductionDesigner = string.IsNullOrWhiteSpace(DesignerTB.Text) ? "Не указан" : DesignerTB.Text;
                        playToUpdate.ConductorDirector = ConductorTB.Text;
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