using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MedTrackApp.Classes;
using MedTrackApp.Models;
using MedTrackApp.Windows;

namespace MedTrackApp.Pages
{
    public partial class AppointmentsPage : Page
    {
        private readonly ApiService _apiService;

        public AppointmentsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadAppointments();
        }

        private async void LoadAppointments(string filter = null)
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
                if (filter != null)
                    AppointmentsList.ItemsSource = appointments.Where(a => a.PatientName.Contains(filter) || a.DoctorName.Contains(filter));
                else
                    AppointmentsList.ItemsSource = appointments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки приемов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditAppointmentWindow(_apiService);
            if (window.ShowDialog() == true)
            {
                LoadAppointments();
            }
        }

        private void EditAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsList.SelectedItem is Appointment selectedAppointment)
            {
                var window = new AddEditAppointmentWindow(_apiService, selectedAppointment);
                if (window.ShowDialog() == true)
                {
                    LoadAppointments();
                }
            }
            else
            {
                MessageBox.Show("Выберите прием для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsList.SelectedItem is Appointment selectedAppointment)
            {
                var result = MessageBox.Show($"Удалить прием от {selectedAppointment.Date:dd.MM.yyyy HH:mm}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _apiService.DeleteAppointmentAsync(selectedAppointment.Id);
                        LoadAppointments();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите прием для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void FindPatient_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments(FindTextBox.Text);
        }
    }
}
