using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using UTS_72230635.Shared.DTO;

namespace UTS_72230635.Shared.Services
{
    public class CourseService : ICourseService
    {
        private readonly HttpClient _http;
        public CourseService(HttpClient http) => _http = http;

        public async Task<List<CourseDto>> GetAllAsync(string? search = null)
        {
            var url = "api/course";
            if (!string.IsNullOrWhiteSpace(search)) url += $"?search={search}";
            return await _http.GetFromJsonAsync<List<CourseDto>>(url) ?? new List<CourseDto>();
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
            => await _http.GetFromJsonAsync<CourseDto>($"api/course/{id}");

        public async Task AddAsync(CourseDto course)
            => await _http.PostAsJsonAsync("api/course", course);

        public async Task UpdateAsync(CourseDto course)
            => await _http.PutAsJsonAsync($"api/course/{course.CourseId}", course);

        public async Task DeleteAsync(int id)
            => await _http.DeleteAsync($"api/course/{id}");
    }
}
