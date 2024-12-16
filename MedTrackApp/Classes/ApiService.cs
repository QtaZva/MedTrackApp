using MedTrackApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MedTrackApp.Classes
{
    internal class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5232/api/") // Адрес твоего API
            };
        }

        public async Task<Patient> GetPatientByIdAsync(string id)
        {
            var response = await _httpClient.GetAsync($"patients/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Patient>(json);
            }
            return null;
        }
    }
}
