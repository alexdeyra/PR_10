using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class RegisterPage : Page
    {
        private string doctorsPath;

        public RegisterPage()
        {
            InitializeComponent();
            doctorsPath = System.IO.Path.Combine(AppContext.BaseDirectory, @"files\doctors\");
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string lastName = LastNameTextBox.Text.Trim();
                string name = NameTextBox.Text.Trim();
                string middleName = MiddleNameTextBox.Text.Trim();
                string specialisation = SpecialisationTextBox.Text.Trim();
                string password = PasswordTextBox.Text.Trim();

                if (lastName == "Введите фамилию" || string.IsNullOrWhiteSpace(lastName) ||
                    name == "Введите имя" || string.IsNullOrWhiteSpace(name) ||
                    middleName == "Введите отчество" || string.IsNullOrWhiteSpace(middleName) ||
                    specialisation == "Введите специализацию" || string.IsNullOrWhiteSpace(specialisation) ||
                    password == "Введите пароль" || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (password.Length < 4)
                {
                    MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string doctorId = GenerateDoctorId();
                string filename = $"D_{doctorId}.json";
                string fullPath = System.IO.Path.Combine(doctorsPath, filename);

                var doctorData = new Doctor
                {
                    LastName = CleanText(lastName),
                    Name = CleanText(name),
                    MiddleName = CleanText(middleName),
                    Specialisation = CleanText(specialisation),
                    Password = CleanText(password)
                };

                string json = JsonSerializer.Serialize(doctorData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                System.IO.File.WriteAllText(fullPath, json);

                MessageBox.Show($"Доктор зарегистрирован! Ваш ID: {doctorId}\nЗапомните его для входа!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private string GenerateDoctorId()
        {
            System.Random rnd = new System.Random();
            string id;
            do
            {
                id = rnd.Next(10000, 99999).ToString();
            }
            while (System.IO.File.Exists(System.IO.Path.Combine(doctorsPath, $"D_{id}.json")));
            return id;
        }

        private string CleanText(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            char[] dangerousChars = { '<', '>', '|', '\"', ':', '?', '*' };
            foreach (char c in dangerousChars)
            {
                input = input.Replace(c.ToString(), "");
            }
            return input.Trim();
        }

        private void TextBox_GotFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            if (sender is TextBox textBox && textBox.Foreground == System.Windows.Media.Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Foreground = System.Windows.Media.Brushes.Gray;
                if (textBox == LastNameTextBox) textBox.Text = "Введите фамилию";
                else if (textBox == NameTextBox) textBox.Text = "Введите имя";
                else if (textBox == MiddleNameTextBox) textBox.Text = "Введите отчество";
                else if (textBox == SpecialisationTextBox) textBox.Text = "Введите специализацию";
                else if (textBox == PasswordTextBox) textBox.Text = "Введите пароль";
            }
        }
    }
}