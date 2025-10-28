using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using UTS_72230635.Shared.DTO;

namespace UTS_72230635.Shared.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly HttpClient _http;
        public TrainerService(HttpClient http) => _http = http;

        public async Task<List<TrainerDto>> GetAllAsync(string? search = null)
        {
            var url = "api/trainer";
            if (!string.IsNullOrWhiteSpace(search)) url += $"?search={search}";
            return await _http.GetFromJsonAsync<List<TrainerDto>>(url) ?? new List<TrainerDto>();
        }

        public async Task<TrainerDto?> GetByIdAsync(int id)
            => await _http.GetFromJsonAsync<TrainerDto>($"api/trainer/{id}");

        public async Task AddAsync(TrainerDto trainer)
            => await _http.PostAsJsonAsync("api/trainer", trainer);

        public async Task UpdateAsync(TrainerDto trainer)
            => await _http.PutAsJsonAsync($"api/trainer/{trainer.TrainerId}", trainer);

        public async Task DeleteAsync(int id)
            => await _http.DeleteAsync($"api/trainer/{id}");
    }
}
