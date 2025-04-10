using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MedTrackApp.Classes;
using MedTrackApp.Models;
using MongoDB.Bson;

namespace MedTrackApp.Windows
{
    public partial class AddEditAppointmentWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly Appointment _appointment;

        public AddEditAppointmentWindow(ApiService apiService, Appointment appointment = null)
        {
            InitializeComponent();
            _apiService = apiService;
            _appointment = appointment;

            LoadComboBoxes();

            if (_appointment != null)
            {
                PatientComboBox.SelectedValue = _appointment.PatientId;
                DoctorComboBox.SelectedValue = _appointment.DoctorId;
                DatePicker.SelectedDate = _appointment.Date;
                StatusComboBox.SelectedItem = StatusComboBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString() == _appointment.Status);
                ResultTextBox.Text = _appointment.Result;
            }
        }

        private async void LoadComboBoxes()
        {
            try
            {
                var patients = await _apiService.GetPatientsAsync();
                PatientComboBox.ItemsSource = patients;
                var doctors = await _apiService.GetDoctorsAsync();
                DoctorComboBox.ItemsSource = doctors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (PatientComboBox.SelectedValue == null ||
                DoctorComboBox.SelectedValue == null ||
                !DatePicker.SelectedDate.HasValue ||
                string.IsNullOrEmpty(ResultTextBox.Text) ||
                StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var appointment = _appointment ?? new Appointment { Id = ObjectId.GenerateNewId().ToString() };
            appointment.PatientId = PatientComboBox.SelectedValue.ToString();
            appointment.DoctorId = DoctorComboBox.SelectedValue.ToString();
            appointment.Date = DatePicker.SelectedDate.Value;
            appointment.Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            appointment.Result = ResultTextBox.Text;
            try
            {
                if (_appointment == null)
                    await _apiService.CreateAppointmentAsync(appointment);
                else
                    await _apiService.UpdateAppointmentAsync(appointment.Id, appointment);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
    }
}
