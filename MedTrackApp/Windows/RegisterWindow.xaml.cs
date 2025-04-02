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
using System.Windows.Shapes;
using MedTrackApp.Classes;

namespace MedTrackApp.Windows
{
    public partial class RegisterWindow : Window
    {
        private readonly ApiService _apiService;

        public RegisterWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailTextBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите email и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var response = await _apiService.RegisterAsync(email, password);
                MessageBox.Show(response, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close(); // Закрываем окно после успешной регистрации
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close(); // Просто закрываем окно
        }
    }
}
