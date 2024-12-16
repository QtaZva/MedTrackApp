using MedTrackApp.Classes;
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

namespace MedTrackApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;

        public MainWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void FindPatientButton_Click(object sender, RoutedEventArgs e)
        {
            string id = PatientIdTextBox.Text;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Введите ID пациента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var patient = await _apiService.GetPatientByIdAsync(id);
                if (patient != null)
                {
                    PatientInfoTextBlock.Text = $"Имя: {patient.Name}\n" +
                                                $"Возраст: {patient.Age}\n" +
                                                $"Диагноз: {patient.Diagnosis}\n" +
                                                $"Телефон: {patient.Phone}\n" +
                                                $"Адрес: {patient.Address}\n" +
                                                $"Email: {patient.Email}";
                }
                else
                {
                    PatientInfoTextBlock.Text = "Пациент не найден.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
