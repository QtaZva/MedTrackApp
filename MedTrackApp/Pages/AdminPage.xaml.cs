using MedTrackApp.Classes;
using System.Windows;
using System.Windows.Controls;

namespace MedTrackApp.Pages
{
    public partial class AdminPage : Page
    {
        private readonly ApiService _apiService;

        public AdminPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
        }

        private void Doctors_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.NavigateToDoctors();
        }

        private void PendingUsers_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.NavigateToPendingUsers();
        }
    }
}