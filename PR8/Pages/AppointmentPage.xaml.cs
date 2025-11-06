using PR8.Models;
using PR8.Models;
using PR8.Pages;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class AppointmentPage : Page, INotifyPropertyChanged
    {
        private NewPatient currentPatient;
        private string patientsPath;
        private Appointment currentAppointment_ = new Appointment();

        private ObservableCollection<Appointment> appointmentHistory_ = new ObservableCollection<Appointment>();
        public ObservableCollection<Appointment> AppointmentHistory
        {
            get => appointmentHistory_;
            set
            {
                appointmentHistory_ = value;
                OnPropertyChanged(nameof(AppointmentHistory));
                OnPropertyChanged(nameof(DaysSinceLastAppointment));
            }
        }

        public Appointment CurrentAppointment
        {
            get => currentAppointment_;
            set
            {
                currentAppointment_ = value;
                OnPropertyChanged(nameof(CurrentAppointment));
            }
        }

        public string PatientBirthday => $"Дата рождения: {currentPatient.Birthday:dd.MM.yyyy}";

        public string PatientInfo => $"{currentPatient.LastName} {currentPatient.Name} {currentPatient.MiddleName}";
        public string PatientAge => $"Возраст: {currentPatient.AgeDisplay}";
        public string PatientPhone => $"Телефон: {currentPatient.FormattedPhoneNumber}";
        public string DaysSinceLastAppointment => currentPatient.DaysSinceLastAppointmentDisplay;

        public AppointmentPage(NewPatient patient)
        {
            InitializeComponent();
            currentPatient = patient;
            patientsPath = Path.Combine(AppContext.BaseDirectory, "files", "patients");

            LoadPatientInfo();
            LoadAppointmentHistory();
            DataContext = this;
        }

        private void LoadPatientInfo()
        {
            OnPropertyChanged(nameof(PatientInfo));
            OnPropertyChanged(nameof(PatientAge));
            OnPropertyChanged(nameof(PatientBirthday));
            OnPropertyChanged(nameof(PatientPhone));
            OnPropertyChanged(nameof(DaysSinceLastAppointment));
        }

        private void LoadAppointmentHistory()
        {
            try
            {
                AppointmentHistory.Clear();

                if (currentPatient.AppointmentStories != null)
                {
                    foreach (var appointment in currentPatient.AppointmentStories.OrderByDescending(a => a.Date))
                    {
                        AppointmentHistory.Add(appointment);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории приемов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка валидности данных
                if (!CurrentAppointment.IsValid)
                {
                    MessageBox.Show("Заполните диагноз и рекомендации", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Очистка текста от опасных символов
                CurrentAppointment.Diagnosis = CleanText(CurrentAppointment.Diagnosis);
                CurrentAppointment.Recommendations = CleanText(CurrentAppointment.Recommendations);

                // Установка даты и ID доктора
                CurrentAppointment.Date = DateTime.Now;
                CurrentAppointment.DoctorId = 12345; // Здесь должен быть ID текущего доктора

                // Добавляем в историю пациента
                if (currentPatient.AppointmentStories == null)
                    currentPatient.AppointmentStories = new ObservableCollection<Appointment>();

                currentPatient.AppointmentStories.Add(CurrentAppointment);

                // Сохраняем в файл
                SavePatientToFile();

                // Обновляем список на экране
                LoadAppointmentHistory();

                // Создаем новый прием для следующего ввода
                CurrentAppointment = new Appointment();

                // Обновляем информацию о днях с последнего приема
                OnPropertyChanged(nameof(DaysSinceLastAppointment));

                MessageBox.Show("Прием успешно сохранен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении приема: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SavePatientToFile()
        {
            try
            {
                // Находим файл пациента по ФИО
                var patientFiles = Directory.GetFiles(patientsPath, "P_*.json");
                foreach (var file in patientFiles)
                {
                    string json = File.ReadAllText(file);
                    var patient = JsonSerializer.Deserialize<NewPatient>(json);

                    if (patient != null &&
                        patient.LastName == currentPatient.LastName &&
                        patient.Name == currentPatient.Name &&
                        patient.MiddleName == currentPatient.MiddleName)
                    {
                        // Обновляем историю приемов
                        patient.AppointmentStories = currentPatient.AppointmentStories;

                        // Сохраняем обратно
                        string updatedJson = JsonSerializer.Serialize(patient, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });

                        File.WriteAllText(file, updatedJson);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения пациента: {ex.Message}");
            }
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(currentPatient));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            char[] dangerousChars = { '<', '>', '|', '\"', ':', '?', '*', '/', '\\' };
            foreach (char c in dangerousChars)
            {
                text = text.Replace(c.ToString(), "");
            }

            return text.Trim();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}