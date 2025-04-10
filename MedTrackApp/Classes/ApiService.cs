using MedTrackApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MedTrackApp.Classes
{
    public class ApiService 
    {
        private readonly HttpClient _httpClient;
        private string _token;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5232/api/")
            };
        }
        //Register/Login/Profile
        public async Task<string> RegisterAsync(string email, string password)
        {
            var request = new { Email = email, Password = password };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/register", content);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }

        public async Task LoginAsync(string email, string password)
        {
            var request = new { Email = email, Password = password };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/login", content);
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                _token = result.token;
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            }
            else
            {
                throw new Exception(await response.Content.ReadAsStringAsync());
            }
        }
        public async Task UpdateCurrentUserAsync(User user)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync("users/me", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        //Patients
        public async Task<List<Patient>> GetPatientsAsync()
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync("patients");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Patient>>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task<Patient> GetPatientByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync($"patients/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Patient>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task CreatePatientAsync(Patient patient)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(patient);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("patients", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task UpdatePatientAsync(string id, Patient patient)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(patient);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"patients/{id}", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }

        public async Task DeletePatientAsync(string id)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.DeleteAsync($"patients/{id}");
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        //Appointments
        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync("appointments");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Appointment>>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task CreateAppointmentAsync(Appointment appointment)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(appointment);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("appointments", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }

        public async Task UpdateAppointmentAsync(string id, Appointment appointment)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(appointment);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"appointments/{id}", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }

        public async Task DeleteAppointmentAsync(string id)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.DeleteAsync($"appointments/{id}");
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        //Admin
        public async Task<List<User>> GetUsersAsync()
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync("users");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<User>>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task DeleteDoctorAsync(string id)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.DeleteAsync($"doctors/{id}");
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task<List<User>> GetPendingUsersAsync()
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync("auth/pending-users");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<User>>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task<User> GetUserByDoctorIdAsync(string doctorId)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync($"users/by-doctor/{doctorId}");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<User>(json);
        }

        public async Task AssignDoctorAsync(string userId, string doctorId)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var request = new { UserId = userId, DoctorId = doctorId };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/assign-doctor", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task DeleteUserAsync(string userId)
        {
            var response = await _httpClient.DeleteAsync($"users/{userId}");
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }

        public async Task<User> GetCurrentUserAsync()
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему. Токен отсутствует.");

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(_token);
            var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                throw new Exception("Не удалось извлечь ID пользователя из токена.");

            var response = await _httpClient.GetAsync($"users/{userId}");
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка API: {response.StatusCode} - {errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<User>(json);
        }
        //Doctors
        public async Task CreateDoctorAsync(Doctor doctor)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(doctor);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("doctors", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task<Doctor> GetDoctorByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync($"doctors/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Doctor>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var response = await _httpClient.GetAsync("doctors");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Doctor>>(json);
            }
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        public async Task UpdateDoctorAsync(string id, Doctor doctor)
        {
            if (string.IsNullOrEmpty(_token))
                throw new Exception("Необходимо войти в систему.");

            var json = JsonConvert.SerializeObject(doctor);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"doctors/{id}", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());
        }

    }
}
