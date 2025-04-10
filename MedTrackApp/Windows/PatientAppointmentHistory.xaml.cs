using System.Linq;
using System;
using System.Windows;
using MedTrackApp.Classes;
using MedTrackApp.Models;

namespace MedTrackApp.Windows
{
    public partial class PatientAppointmentHistory : Window
    {
        private readonly ApiService _apiService;
        private Patient _patient;
        public PatientAppointmentHistory(ApiService apiService, Patient patient)
        {
            InitializeComponent();
            _apiService = apiService;
            _patient = patient;
            LoadAppointments();
        }
        private async void LoadAppointments()
        {
            try
            {
                var appointments = await _apiService.GetAppointmentsAsync();
                foreach (var appointment in appointments)
                {
                    var patient = await _apiService.GetPatientByIdAsync(appointment.PatientId);
                    appointment.PatientName = patient?.Name ?? "Неизвестно";
                    var doctor = await _apiService.GetDoctorByIdAsync(appointment.DoctorId);
                    appointment.DoctorName = doctor?.Name ?? "Неизвестно";
                }
                AppointmentsList.ItemsSource = appointments.Where(a => a.PatientId == _patient.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки приемов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Border_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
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
