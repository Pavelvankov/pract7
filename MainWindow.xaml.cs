using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using Newtonsoft.Json;
using pract7;
using System.Runtime.CompilerServices;

namespace WpfApp1
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public User CurrentUser { get; set; } = new User();
        public Patient CurrentPatient { get; set; } = new Patient();
        public Patient NewPatient { get; set; } = new Patient();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            UpdateFileCounts();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CurrentUser.Name) ||
                string.IsNullOrWhiteSpace(CurrentUser.LastName) ||
                string.IsNullOrWhiteSpace(CurrentUser.MiddleName) ||
                string.IsNullOrWhiteSpace(CurrentUser.Specialisation) ||
                string.IsNullOrWhiteSpace(CurrentUser.Password) ||
                string.IsNullOrWhiteSpace(RegConfirmPasswordTextBox.Text))
            {
                MessageBox.Show("Все поля обязательны для заполнения");
                return;
            }
            if (RegConfirmPasswordTextBox.Text != CurrentUser.Password)
            {
                MessageBox.Show("Пароль должен совпадать");
                return;
            }

            int newUserID = GenerateId();

            var newUser = new User
            {
                Id = newUserID,
                Name = CurrentUser.Name,
                LastName = CurrentUser.LastName,
                MiddleName = CurrentUser.MiddleName,
                Specialisation = CurrentUser.Specialisation,
                Password = CurrentUser.Password

            };
            if (SaveUser(newUser))
            {

                CurrentUser.Id = newUser.Id;
                CurrentUser.Name = newUser.Name;
                CurrentUser.LastName = newUser.LastName;
                CurrentUser.MiddleName = newUser.MiddleName;
                CurrentUser.Specialisation = newUser.Specialisation;
                CurrentUser.Password = newUser.Password;
                ShowUserInfo();
                MessageBox.Show($"Регистрация успешна! Ваш ID: {newUserID}");
                ClearRegForm();
                UpdateFileCounts();
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении пользователя");
            }
        }

        private void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LogId.Text) ||
                string.IsNullOrWhiteSpace(LogPass.Text))
            {
                MessageBox.Show("Все поля обязательны для заполнения");
                return;
            }
            if (!int.TryParse(LogId.Text, out int userId))
            {
                MessageBox.Show("ID должен быть числом");
                return;
            }
            string filePath = GetUser(userId);
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Пользователь с таким ID не найден");
            }
            try
            {
                string json = File.ReadAllText(filePath);
                var user = JsonConvert.DeserializeObject<User>(json);
                if (user.Password == LogPass.Text)
                {
                    ShowUserInfo();
                    CurrentUser.Id = user.Id;
                    CurrentUser.Name = user.Name;
                    CurrentUser.LastName = user.LastName;
                    CurrentUser.MiddleName = user.MiddleName;
                    CurrentUser.Specialisation = user.Specialisation;
                    CurrentUser.Password = user.Password;
                    ClearLogForm();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка при загрузке пользователя");
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewPatient.NameP) ||
                string.IsNullOrWhiteSpace(NewPatient.LastNameP) ||
                string.IsNullOrWhiteSpace(NewPatient.MiddleNameP) ||
                string.IsNullOrWhiteSpace(NewPatient.Birthday))
            {
                MessageBox.Show("Все поля обязательны для заполнения");
                return;
            }
            int newPatientID = GenerateIdPatient();

            var newPatient = new Patient
            {
                IdP = newPatientID,
                NameP = NewPatient.NameP,
                LastNameP = NewPatient.LastNameP,
                MiddleNameP = NewPatient.MiddleNameP,
                Birthday = NewPatient.Birthday
            };
            if (SavePatient(newPatient))
            {
                MessageBox.Show($"Пациент добавлен! ID: {newPatientID}");
                ClearAddForm();
                UpdateFileCounts();
            }
        }

        private Patient originalPatient;
        private void Search_button(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchPatienIDTextBox.Text))
            {
                MessageBox.Show("Введите ID пациента");
                return;
            }

            if (!int.TryParse(SearchPatienIDTextBox.Text, out int patientId))
            {
                MessageBox.Show("ID должен быть числом");
                return;
            }

            string filePath = GetPatient(patientId);
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Пациент с таким ID не найден");
                PatientInfo.Visibility = Visibility.Collapsed;
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var patient = JsonConvert.DeserializeObject<Patient>(json);

                originalPatient = new Patient
                {
                    IdP = patient.IdP,
                    NameP = patient.NameP,
                    LastNameP = patient.LastNameP,
                    MiddleNameP = patient.MiddleNameP,
                    Birthday = patient.Birthday
                };

                CurrentPatient.IdP = patient.IdP;
                CurrentPatient.NameP = patient.NameP;
                CurrentPatient.LastNameP = patient.LastNameP;
                CurrentPatient.MiddleNameP = patient.MiddleNameP;
                CurrentPatient.Birthday = patient.Birthday;

                PatientInfo.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                PatientInfo.Visibility = Visibility.Collapsed;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (originalPatient == null)
            {
                MessageBox.Show("Нет данных для сохранения");
                return;
            }

            CurrentPatient.IdP = originalPatient.IdP;

            if (SavePatient(CurrentPatient))
            {
                originalPatient = new Patient
                {
                    IdP = CurrentPatient.IdP,
                    NameP = CurrentPatient.NameP,
                    LastNameP = CurrentPatient.LastNameP,
                    MiddleNameP = CurrentPatient.MiddleNameP,
                    Birthday = CurrentPatient.Birthday
                };

                MessageBox.Show("Данные пациента успешно сохранены");
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении пациента");
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (originalPatient == null)
            {
                MessageBox.Show("Нет данных для сброса");
                return;
            }

            CurrentPatient.NameP = originalPatient.NameP;
            CurrentPatient.LastNameP = originalPatient.LastNameP;
            CurrentPatient.MiddleNameP = originalPatient.MiddleNameP;
            CurrentPatient.Birthday = originalPatient.Birthday;

            MessageBox.Show("Данные сброшены до последней сохранённой версии");
        }

        private void SearchPriem_button(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchPatienIDPriemTextBox.Text))
            {
                MessageBox.Show("Введите ID пациента");
                return;
            }

            if (!int.TryParse(SearchPatienIDPriemTextBox.Text, out int patientId))
            {
                MessageBox.Show("ID должен быть числом");
                return;
            }

            string filePath = GetPatient(patientId);
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Пациент с таким ID не найден");
                PatientInfo.Visibility = Visibility.Collapsed;
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var patient = JsonConvert.DeserializeObject<Patient>(json);

                originalPatient = new Patient
                {
                    IdP = patient.IdP,
                    NameP = patient.NameP,
                    LastNameP = patient.LastNameP,
                    MiddleNameP = patient.MiddleNameP,
                    Birthday = patient.Birthday,
                    Diagnosis = patient.Diagnosis,
                    Recomendations = patient.Recomendations,
                };

                CurrentPatient.IdP = patient.IdP;
                CurrentPatient.NameP = patient.NameP;
                CurrentPatient.LastNameP = patient.LastNameP;
                CurrentPatient.MiddleNameP = patient.MiddleNameP;
                CurrentPatient.Birthday = patient.Birthday;
                CurrentPatient.Diagnosis = patient.Diagnosis;
                CurrentPatient.Recomendations = patient.Recomendations;

                PatientInfo.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                PatientInfo.Visibility = Visibility.Collapsed;
            }
        }

        private void SaveButtonPriem_Click(object sender, RoutedEventArgs e)
        {
            if (originalPatient == null)
            {
                MessageBox.Show("Нет данных для сохранения");
                return;
            }

            CurrentPatient.IdP = originalPatient.IdP;

            if (SavePatient(CurrentPatient))
            {
                originalPatient = new Patient
                {
                    IdP = CurrentPatient.IdP,
                    NameP = CurrentPatient.NameP,
                    LastNameP = CurrentPatient.LastNameP,
                    MiddleNameP = CurrentPatient.MiddleNameP,
                    LastAppointment = CurrentPatient.LastAppointment,
                    Birthday = CurrentPatient.Birthday,
                    Diagnosis = CurrentPatient.Diagnosis,
                    Recomendations = CurrentPatient.Recomendations,
                };

                MessageBox.Show("Данные пациента успешно сохранены");
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении пациента");
            }
        }

        private void ShowUserInfo()
        {
            UserInfo.Visibility = Visibility.Visible;
        }

        private void ClearLogForm()
        {
            LogId.Clear();
            LogPass.Clear();
        }

        private void ClearRegForm()
        {
            CurrentUser.Name = "";
            CurrentUser.LastName = "";
            CurrentUser.MiddleName = "";
            CurrentUser.Specialisation = "";
            CurrentUser.Password = "";
            RegConfirmPasswordTextBox.Clear();
        }
        private void ClearAddForm()
        {
            NewPatient.NameP = "";
            NewPatient.LastNameP = "";
            NewPatient.MiddleNameP = "";
            NewPatient.Birthday = "";
        }

        private int GenerateId()
        {
            try
            {
                var rnd = new Random();
                for (int i = 0; i < 1000; i++)
                {
                    int id = rnd.Next(1000, 10000);
                    string filePath = GetUser(id);
                    if (!File.Exists(filePath))
                    {
                        return id;
                    }
                }
                return -1;
            }
            catch (Exception) { return -1; }
        }
        private int GenerateIdPatient()
        {
            try
            {
                var rnd = new Random();
                for (int i = 0; i < 10000; i++)
                {
                    int id = rnd.Next(10000, 100000);
                    string filePath = GetPatient(id);
                    if (!File.Exists(filePath))
                    {
                        return id;
                    }
                }
                return -1;
            }
            catch (Exception) { return -1; }
        }

        private string GetUser(int userID)
        {
            return $"D_{userID}.json";
        }
        private string GetPatient(int patientID)
        {
            return $"P_{patientID}.json";
        }

        private void ResetUser(object sender, RoutedEventArgs e)
        {
            CurrentUser.Id = 0;
            CurrentUser.Name = "Имя пользователя";
            CurrentUser.LastName = "Фамилия пользователя";
            CurrentUser.MiddleName = "Отчество пользователя";
            CurrentUser.Specialisation = "Специализация пользователя";
            CurrentUser.Password = "";
        }

        private bool SaveUser(User user)
        {
            try
            {
                string filePath = GetUser(user.Id);
                string json = JsonConvert.SerializeObject(user, Formatting.Indented);
                File.WriteAllText(filePath, json);
                return true;
            }
            catch (Exception) { return false; }
        }
        private bool SavePatient(Patient patient)
        {
            try
            {
                string filePath = GetPatient(patient.IdP);
                string json = JsonConvert.SerializeObject(patient, Formatting.Indented);
                File.WriteAllText(filePath, json);
                return true;
            }
            catch (Exception) { return false; }
        }

        private string _statusBarText = "Всего файлов: 0 Пользователей: 0 Пациентов: 0";
        public string StatusBarText
        {
            get => _statusBarText;
            set
            {
                _statusBarText = value;
                OnPropertyChanged();
            }
        }
        private void UpdateFileCounts()
        {
            try
            {
                int users = Directory.GetFiles(".", "D_*.json").Length;
                int patients = Directory.GetFiles(".", "P_*.json").Length;
                int total = users + patients;

                StatusBarText = $"Всего файлов: {total} Пользователей: {users} Пациентов: {patients}";
            }
            catch
            {
                StatusBarText = "Ошибка подсчёта файлов";
            }
        }
    }
}