using System;
using System.Windows;
using System.Windows.Input;
using MedTrackApp.Classes;
using MedTrackApp.Models;
using MongoDB.Bson;

namespace MedTrackApp.Windows
{
    public partial class AddEditPatientWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly Patient _patient;

        public AddEditPatientWindow(ApiService apiService, Patient patient = null)
        {
            InitializeComponent();
            _apiService = apiService;
            _patient = patient;

            LoadComboBoxes();
            if (_patient != null)
            {
                NameTextBox.Text = _patient.Name;
                AgeTextBox.Text = _patient.Age.ToString();
                DiagnosisTextBox.Text = _patient.Diagnosis;
                PhoneTextBox.Text = _patient.Phone;
                AddressTextBox.Text = _patient.Address;
                EmailTextBox.Text = _patient.Email;
                DoctorComboBox.SelectedValue = _patient.DoctorId;
            }
        }

        private async void LoadComboBoxes()
        {
            try
            {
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
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                !int.TryParse(AgeTextBox.Text, out int age) ||
                string.IsNullOrWhiteSpace(DiagnosisTextBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля корректно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var patient = _patient ?? new Patient { Id = ObjectId.GenerateNewId().ToString() };
            patient.Name = NameTextBox.Text;
            patient.Age = age;
            patient.Diagnosis = DiagnosisTextBox.Text;
            patient.Phone = PhoneTextBox.Text;
            patient.Address = AddressTextBox.Text;
            patient.Email = EmailTextBox.Text;
            patient.DoctorId = DoctorComboBox.SelectedValue.ToString();

            try
            {
                if (_patient == null)
                    await _apiService.CreatePatientAsync(patient);
                else
                    await _apiService.UpdatePatientAsync(patient.Id, patient);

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
