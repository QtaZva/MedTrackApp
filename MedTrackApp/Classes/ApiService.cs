using MedTrackApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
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
            throw new Exception($"Ошибка: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
        }
    }
}
