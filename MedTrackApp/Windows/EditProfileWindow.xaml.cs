using System;
using System.Windows;
using System.Windows.Input;
using MedTrackApp.Classes;
using MedTrackApp.Models;

namespace MedTrackApp.Windows
{
    public partial class EditProfileWindow : Window
    {
        private readonly ApiService _apiService;
        private User _user;
        private Doctor _doctor;
        private readonly bool _isAdminMode;

        public EditProfileWindow(ApiService apiService, User user = null, Doctor doctor = null, bool isAdminMode = false)
        {
            InitializeComponent();
            _apiService = apiService;
            _user = user;
            _doctor = doctor;
            _isAdminMode = isAdminMode;

            if (_isAdminMode)
            {
                Title = _doctor == null ? "Добавить нового доктора" : "Редактировать доктора";
                EmailLabel.Visibility = _user != null ? Visibility.Visible : Visibility.Collapsed;
                EmailTextBox.Visibility = _user != null ? Visibility.Visible : Visibility.Collapsed;
            }

            LoadInformation();
        }

        private async void LoadInformation()
        {
            try
            {
                if (_doctor != null && _doctor.Id != null)
                {
                    NameTextBox.Text = _doctor.Name;
                    SpecializationTextBox.Text = _doctor.Specialization;
                    PhoneTextBox.Text = _doctor.Phone;
                    DepartmentTextBox.Text = _doctor.Department;

                    if (_isAdminMode && _user == null && !string.IsNullOrEmpty(_doctor.Id))
                    {
                        try
                        {
                            _user = await _apiService.GetUserByDoctorIdAsync(_doctor.Id);
                            if (_user != null)
                            {
                                EmailTextBox.Text = _user.Email;
                                EmailLabel.Visibility = Visibility.Visible;
                                EmailTextBox.Visibility = Visibility.Visible;
                            }
                        }
                        catch
                        {
                            
                        }
                    }
                }

                if (_user != null)
                {
                    EmailTextBox.Text = _user.Email;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(SpecializationTextBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneTextBox.Text) ||
                string.IsNullOrWhiteSpace(DepartmentTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля корректно", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var updatedDoctor = new Doctor
                {
                    Id = _doctor?.Id ?? MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                    Name = NameTextBox.Text,
                    Specialization = SpecializationTextBox.Text,
                    Phone = PhoneTextBox.Text,
                    Department = DepartmentTextBox.Text
                };

                if (_isAdminMode)
                {
                    if (_doctor == null || string.IsNullOrEmpty(_doctor.Id))
                    {
                        await _apiService.CreateDoctorAsync(updatedDoctor);
                    }
                    else
                    {
                        await _apiService.UpdateDoctorAsync(updatedDoctor.Id, updatedDoctor);

                        if (_user != null && !string.IsNullOrWhiteSpace(EmailTextBox.Text))
                        {
                            _user.Email = EmailTextBox.Text;
                            await _apiService.UpdateCurrentUserAsync(_user);
                        }
                    }
                }
                else
                {
                    await _apiService.UpdateDoctorAsync(updatedDoctor.Id, updatedDoctor);
                    if (_user != null)
                    {
                        _user.Email = EmailTextBox.Text;
                        await _apiService.UpdateCurrentUserAsync(_user);
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}