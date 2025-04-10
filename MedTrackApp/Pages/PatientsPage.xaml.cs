using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MedTrackApp.Classes;
using MedTrackApp.Models;
using MedTrackApp.Windows;

namespace MedTrackApp.Pages
{
    public partial class PatientsPage : Page
    {
        private readonly ApiService _apiService;

        public PatientsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadPatients();
        }

        private async void LoadPatients(string filter = null)
        {
            try
            {
                var patients = await _apiService.GetPatientsAsync();
                foreach (var patient in patients)
                {
                    var doctor = await _apiService.GetDoctorByIdAsync(patient.DoctorId);
                    patient.DoctorName = doctor?.Name ?? "Неизвестно";
                }
                if (filter != null)
                    PatientsList.ItemsSource = patients.Where(p => p.Name.Contains(filter));
                else
                    PatientsList.ItemsSource = patients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditPatientWindow(_apiService);
            if (window.ShowDialog() == true)
            {
                LoadPatients();
            }
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            if (PatientsList.SelectedItem is Patient selectedPatient)
            {
                var window = new AddEditPatientWindow(_apiService, selectedPatient);
                if (window.ShowDialog() == true)
                {
                    LoadPatients();
                }
            }
            else
            {
                MessageBox.Show("Выберите пациента для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeletePatient_Click(object sender, RoutedEventArgs e)
        {
            if (PatientsList.SelectedItem is Patient selectedPatient)
            {
                var result = MessageBox.Show($"Удалить пациента {selectedPatient.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _apiService.DeletePatientAsync(selectedPatient.Id);
                        LoadPatients();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пациента для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FindPatient_Click(object sender, RoutedEventArgs e)
        {
            LoadPatients(FindTextBox.Text);
        }

        private void PatientHistory_Click(object sender, RoutedEventArgs e)
        {
            if (PatientsList.SelectedItem is Patient selectedPatient)
            {
                var window = new PatientAppointmentHistory(_apiService, selectedPatient);
                window.Show();
            }
            else
            {
                MessageBox.Show("Выберите пациента для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
