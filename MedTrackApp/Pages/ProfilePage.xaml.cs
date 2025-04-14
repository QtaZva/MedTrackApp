using System;
using System.Windows;
using System.Windows.Controls;
using MedTrackApp.Classes;
using MedTrackApp.Models;
using MedTrackApp.Windows;

namespace MedTrackApp.Pages
{
    public partial class ProfilePage : Page
    {
        private readonly ApiService _apiService;
        private User _currentUser;
        private Doctor _doctor;

        public ProfilePage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadProfile();
        }

        private async void LoadProfile()
        {
            try
            {
                _currentUser = await _apiService.GetCurrentUserAsync();
                EmailTextBlock.Text = $"Email: {_currentUser.Email}";

                if (_currentUser.Role == "Doctor")
                {
                    _doctor = await _apiService.GetDoctorByIdAsync(_currentUser.DoctorId);
                    if (_doctor != null)
                    {
                        NameTextBlock.Text = $"ФИО: {_doctor.Name}";
                        SpecializationTextBlock.Text = $"Специализация: {_doctor.Specialization}";
                        PhoneTextBlock.Text = $"Телефон: {_doctor.Phone}";
                        DepartmentTextBlock.Text = $"Отделение: {_doctor.Department}";

                        NameTextBlock.Visibility = Visibility.Visible;
                        SpecializationTextBlock.Visibility = Visibility.Visible;
                        PhoneTextBlock.Visibility = Visibility.Visible;
                        DepartmentTextBlock.Visibility = Visibility.Visible;

                        EditButton.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки профиля: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditProfile_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser != null)
            {
                var window = new EditProfileWindow(_apiService, _currentUser, _doctor, false);
                if (window.ShowDialog() == true)
                {
                    LoadProfile();
                }
            }
        }

        private void ExitProfile_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Window.GetWindow(this).Close();
        }
    }
}
