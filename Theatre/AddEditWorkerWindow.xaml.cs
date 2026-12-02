using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Theatre
{
    public partial class AddEditWorkerWindow : Window
    {
        private TheaterWorkers _currentWorker;

        public AddEditWorkerWindow() // Добавление
        {
            InitializeComponent();
            LoadJobTitles();
            Title = "Добавление сотрудника";
            EmploymentDateDP.SelectedDate = DateTime.Today;
        }

        public AddEditWorkerWindow(TheaterWorkers worker) // Редактирование
        {
            InitializeComponent();
            LoadJobTitles();
            _currentWorker = worker;
            Title = "Редактирование сотрудника";

            SurnameTB.Text = worker.LastName;
            NameTB.Text = worker.FirstName;
            PatronymicTB.Text = worker.Patronymic;
            BirthDateDP.SelectedDate = worker.DateOfBirth;
            EmploymentDateDP.SelectedDate = worker.DateOfEmployment;
            PhoneTB.Text = worker.Phone;
            CityTB.Text = worker.City;
            AddressTB.Text = worker.Address;

            JobTitleCB.SelectedValuePath = "ID";
            JobTitleCB.SelectedValue = worker.JobTitleCode;

            if (worker.Gender == "М") GenderCB.SelectedIndex = 0;
            else GenderCB.SelectedIndex = 1;
        }

        private void LoadJobTitles()
        {
            var context = TheatreEntities.GetContext();
            JobTitleCB.ItemsSource = context.JobTitle.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SurnameTB.Text)) { MessageBox.Show("Введите фамилию!"); return; }
            if (string.IsNullOrWhiteSpace(NameTB.Text)) { MessageBox.Show("Введите имя!"); return; }

            if (BirthDateDP.SelectedDate == null) { MessageBox.Show("Выберите дату рождения!"); return; }
            if (EmploymentDateDP.SelectedDate == null) { MessageBox.Show("Выберите дату поступления!"); return; }

            if (BirthDateDP.SelectedDate > DateTime.Today) { MessageBox.Show("Дата рождения не может быть в будущем!"); return; }
            if (EmploymentDateDP.SelectedDate > DateTime.Today) { MessageBox.Show("Дата поступления не может быть в будущем!"); return; }

            if (BirthDateDP.SelectedDate > EmploymentDateDP.SelectedDate)
            {
                MessageBox.Show("Дата рождения не может быть позже даты поступления!");
                return;
            }

            if (JobTitleCB.SelectedItem == null) { MessageBox.Show("Выберите должность!"); return; }
            if (GenderCB.SelectedItem == null) { MessageBox.Show("Выберите пол!"); return; }
            if (string.IsNullOrWhiteSpace(AddressTB.Text)) { MessageBox.Show("Введите адрес!"); return; }
            if (string.IsNullOrWhiteSpace(CityTB.Text)) { MessageBox.Show("Введите название города!"); return; }

            string phone = PhoneTB.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone)) { MessageBox.Show("Введите телефон!"); return; }
            if (!phone.All(char.IsDigit)) { MessageBox.Show("Телефон должен содержать только цифры!"); return; }
            if (phone.Length < 10 || phone.Length > 12) { MessageBox.Show("Неверная длина номера телефона (должно быть 10-12 цифр)!"); return; }

            var selectedJob = JobTitleCB.SelectedItem as JobTitle;
            var selectedGender = (GenderCB.SelectedItem as ComboBoxItem).Content.ToString();

            var contextCheck = TheatreEntities.GetContext();
            int currentId = _currentWorker != null ? _currentWorker.ID : 0;

            bool isDuplicate = contextCheck.TheaterWorkers.Any(w => w.LastName == SurnameTB.Text
                && w.FirstName == NameTB.Text
                && w.Phone == PhoneTB.Text
                && w.ID != currentId);

            if (isDuplicate)
            {
                MessageBox.Show("Сотрудник с такими ФИО и телефоном уже существует!");
                return;
            }

            try
            {
                var context = TheatreEntities.GetContext();

                if (_currentWorker == null) // Добавление
                {
                    var newWorker = new TheaterWorkers
                    {
                        LastName = SurnameTB.Text,
                        FirstName = NameTB.Text,
                        Patronymic = PatronymicTB.Text,
                        DateOfBirth = BirthDateDP.SelectedDate.Value,
                        DateOfEmployment = EmploymentDateDP.SelectedDate.Value,
                        JobTitleCode = selectedJob.ID,
                        Gender = selectedGender,
                        Phone = PhoneTB.Text,
                        City = string.IsNullOrWhiteSpace(CityTB.Text) ? "Не указан" : CityTB.Text,
                        Address = AddressTB.Text
                    };
                    context.TheaterWorkers.Add(newWorker);
                }
                else // Редактирование
                {
                    var workerToUpdate = context.TheaterWorkers.FirstOrDefault(w => w.ID == _currentWorker.ID);
                    if (workerToUpdate != null)
                    {
                        workerToUpdate.LastName = SurnameTB.Text;
                        workerToUpdate.FirstName = NameTB.Text;
                        workerToUpdate.Patronymic = PatronymicTB.Text;
                        workerToUpdate.DateOfBirth = BirthDateDP.SelectedDate.Value;
                        workerToUpdate.DateOfEmployment = EmploymentDateDP.SelectedDate.Value;
                        workerToUpdate.JobTitleCode = selectedJob.ID;
                        workerToUpdate.Gender = selectedGender;
                        workerToUpdate.Phone = PhoneTB.Text;
                        workerToUpdate.City = string.IsNullOrWhiteSpace(CityTB.Text) ? "Не указан" : CityTB.Text;
                        workerToUpdate.Address = AddressTB.Text;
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