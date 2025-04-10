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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MedTrackApp.Classes;
using MedTrackApp.Models;
using MedTrackApp.Windows;

namespace MedTrackApp.Pages
{
    public partial class DoctorsViewPage : Page
    {
        private readonly ApiService _apiService;
        public DoctorsViewPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadDoctors();
        }
        private async void LoadDoctors(string filter = null)
        {
            try
            {
                var doctors = await _apiService.GetDoctorsAsync();
                if (filter != null)
                    DoctorsList.ItemsSource = doctors.Where(p => p.Name.Contains(filter));
                else
                    DoctorsList.ItemsSource = doctors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void AddDoctor_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditProfileWindow(_apiService, null, null, true);
            if (window.ShowDialog() == true)
            {
                LoadDoctors();
            }
        }

        private void EditDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (DoctorsList.SelectedItem is Doctor selectedDoctor)
            {
                var window = new EditProfileWindow(_apiService, null, selectedDoctor, true);
                if (window.ShowDialog() == true)
                {
                    LoadDoctors();
                }
            }
            else
            {
                MessageBox.Show("Выберите доктора для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeleteDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (DoctorsList.SelectedItem is Doctor selectedDoctor)
            {
                var result = MessageBox.Show($"Удалить доктора {selectedDoctor.Name}? Все его записи будут переназначены на 'Удалённый доктор'.",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var user = await _apiService.GetUserByDoctorIdAsync(selectedDoctor.Id);

                        await ReassignDoctorReferences(selectedDoctor.Id);

                        if (user != null)
                        {
                            await _apiService.DeleteUserAsync(user.Id);
                        }

                        await _apiService.DeleteDoctorAsync(selectedDoctor.Id);

                        LoadDoctors();
                        MessageBox.Show("Доктор успешно удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите доктора для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private const string DeletedDoctorId = "67f7fc10d244341ab774fa79";

        private async Task ReassignDoctorReferences(string doctorId)
        {
            var allPatients = await _apiService.GetPatientsAsync();
            var patientsToUpdate = allPatients.Where(p => p.DoctorId == doctorId).ToList();

            foreach (var patient in patientsToUpdate)
            {
                patient.DoctorId = DeletedDoctorId;
                patient.DoctorName = "[ДАННЫЕ УДАЛЕНЫ]";
                await _apiService.UpdatePatientAsync(patient.Id, patient);
            }

            var allAppointments = await _apiService.GetAppointmentsAsync();
            var appointmentsToUpdate = allAppointments.Where(a => a.DoctorId == doctorId).ToList();

            foreach (var app in appointmentsToUpdate)
            {
                app.DoctorId = DeletedDoctorId;
                app.DoctorName = "[ДАННЫЕ УДАЛЕНЫ]";
                await _apiService.UpdateAppointmentAsync(app.Id, app);
            }
        }

        private void FindDoctor_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctors(FindTextBox.Text);
        }
    }
}
