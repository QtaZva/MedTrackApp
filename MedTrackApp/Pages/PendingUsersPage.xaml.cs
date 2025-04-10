using System.Collections.Generic;
using System.Windows;
using System;
using System.Windows.Controls;
using MedTrackApp.Classes;
using MedTrackApp.Models;

namespace MedTrackApp.Pages
{
    public partial class PendingUsersPage : Page
    {
        private readonly ApiService _apiService;
        public List<Doctor> Doctors { get; set; }

        public PendingUsersPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            DataContext = this;
            LoadPendingUsers();
        }

        private async void LoadPendingUsers()
        {
            try
            {
                var response = await _apiService.GetPendingUsersAsync();
                PendingUsersList.ItemsSource = response;

                Doctors = await _apiService.GetDoctorsAsync();
                PendingUsersList.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void AssignDoctorButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var userId = button?.Tag.ToString();
            var stackPanel = button?.Parent as StackPanel;
            var doctorComboBox = stackPanel?.FindName("DoctorComboBox") as ComboBox;
            var doctorId = doctorComboBox?.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(doctorId))
            {
                MessageBox.Show("Выберите доктора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                await _apiService.AssignDoctorAsync(userId, doctorId);
                MessageBox.Show("Доктор успешно привязан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPendingUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
