using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Theatre
{
    public partial class AddEditPlayWindow : Window
    {
        private Plays _currentPlay;

        // «пустой» элемент для дирижёра
        private TheaterWorkers _emptyConductor;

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

            GenreCB.SelectedValuePath = "ID";
            GenreCB.SelectedValue = play.GenreCode;
            TypeCB.SelectedValuePath = "ID";
            TypeCB.SelectedValue = play.TypeCode;

            // Подставляем ФИО в комбобоксы (в БД хранится строка)
            SelectByName(DirectorCB, play.Director);
            SelectByName(DesignerCB, play.ProductionDesigner);
            SelectByName(ConductorCB, play.ConductorDirector);
        }

        private void LoadComboBoxes()
        {
            var context = TheatreEntities.GetContext();

            GenreCB.ItemsSource = context.Genre.ToList();
            TypeCB.ItemsSource = context.Type.ToList();

            // Режиссер = JobTitleCode 3
            DirectorCB.ItemsSource = context.TheaterWorkers
                .Where(w => w.JobTitleCode == 3)
                .OrderBy(w => w.LastName)
                .ToList();

            // Художник = JobTitleCode 4
            DesignerCB.ItemsSource = context.TheaterWorkers
                .Where(w => w.JobTitleCode == 4)
                .OrderBy(w => w.LastName)
                .ToList();

            // Дирижер = JobTitleCode 6 + пункт «(нет)»
            var conductors = context.TheaterWorkers
                .Where(w => w.JobTitleCode == 6)
                .OrderBy(w => w.LastName)
                .ToList();

            _emptyConductor = new TheaterWorkers { ID = -1, LastName = "(нет)" };
            conductors.Insert(0, _emptyConductor);
            ConductorCB.ItemsSource = conductors;
        }

        // Выбрать в комбобоксе элемент по строке ФИО; если не найден — оставить пусто
        private void SelectByName(ComboBox cb, string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                if (cb == ConductorCB && cb.ItemsSource != null)
                    cb.SelectedItem = _emptyConductor;
                return;
            }

            var list = cb.ItemsSource as IEnumerable<TheaterWorkers>;
            if (list == null) return;

            var match = list.FirstOrDefault(w => w.FullName == fullName);
            if (match != null)
                cb.SelectedItem = match;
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

            if (DirectorCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите режиссера!");
                return;
            }

            if (DesignerCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите художника-постановщика!");
                return;
            }

            var selectedGenre = GenreCB.SelectedItem as Genre;
            var selectedType = TypeCB.SelectedItem as Type;
            var selectedDirector = DirectorCB.SelectedItem as TheaterWorkers;
            var selectedDesigner = DesignerCB.SelectedItem as TheaterWorkers;

            // Дирижёр может быть не выбран / выбран «(нет)»
            TheaterWorkers selectedConductor = ConductorCB.SelectedItem as TheaterWorkers;
            if (selectedConductor == _emptyConductor)
                selectedConductor = null;

            // В БД пишем "Фамилия И.О."
            string directorName = selectedDirector.ShortName;
            string designerName = selectedDesigner.ShortName;
            string conductorName = selectedConductor?.ShortName;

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
                        Director = directorName,
                        ProductionDesigner = designerName,
                        ConductorDirector = conductorName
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
                        playToUpdate.Director = directorName;
                        playToUpdate.ProductionDesigner = designerName;
                        playToUpdate.ConductorDirector = conductorName;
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