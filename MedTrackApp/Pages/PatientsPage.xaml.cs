using System;
using System.Linq;
using System.Threading.Tasks;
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
                    if (patient.DoctorId != null)
                    {
                        var doctor = await _apiService.GetDoctorByIdAsync(patient.DoctorId);
                        patient.DoctorName = doctor?.Name ?? "Неизвестно";
                    }
                    else
                    {
                        patient.DoctorName = "Не назначен";
                    }
                }

                var filteredPatients = patients
                    .Where(p => p.Id != "67fd0ee43708fc070ded8a97");

                if (filter != null)
                    filteredPatients = filteredPatients.Where(p => p.Name.Contains(filter));

                PatientsList.ItemsSource = filteredPatients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
                var result = MessageBox.Show(
                    $"Удалить пациента {selectedPatient.Name}? Все его записи будут переназначены.",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        const string deletedPatientId = "67fd0ee43708fc070ded8a97";

                        await ReassignPatientReferences(selectedPatient.Id, deletedPatientId);

                        await _apiService.DeletePatientAsync(selectedPatient.Id);

                        LoadPatients();
                        MessageBox.Show("Пациент успешно удалён", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пациента для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        public async Task ReassignPatientReferences(string patientId, string deletedPatientId)
        {
            var appointments = await _apiService.GetAppointmentsAsync();
            foreach (var app in appointments.Where(a => a.PatientId == patientId))
            {
                app.PatientId = deletedPatientId;
                app.PatientName = "[ДАННЫЕ УДАЛЕНЫ]";
                await _apiService.UpdateAppointmentAsync(app.Id, app);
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
