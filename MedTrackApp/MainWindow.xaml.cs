using MedTrackApp.Classes;
using System;
using System.Security.Claims;
using System.Windows;
using System.Windows.Input;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using MedTrackApp.Pages;

namespace MedTrackApp
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly string _userRole;

        public MainWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));

            _userRole = GetUserRoleFromToken();
            if (_userRole == "Admin")
                AdminLink.Visibility = Visibility.Visible;

            MainFrame.Navigate(new WelcomePage());
        }

        private string GetUserRoleFromToken()
        {
            var token = _apiService.GetType().GetField("_token", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_apiService)?.ToString();
            if (string.IsNullOrEmpty(token))
                return "Doctor";

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "Doctor";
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

        private void Logo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new WelcomePage());
        }

        private void AdminLink_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new AdminPage(_apiService));
        }

        private void ProfileLink_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage(_apiService));
        }

        private void PatientsLink_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new PatientsPage(_apiService));
        }

        private void AppointmentsLink_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new AppointmentsPage(_apiService));
        }
        public void NavigateToDoctors()
        {
            MainFrame.Navigate(new DoctorsViewPage(_apiService));
        }
        public void NavigateToPendingUsers()
        {
            MainFrame.Navigate(new PendingUsersPage(_apiService));
        }
    }
}