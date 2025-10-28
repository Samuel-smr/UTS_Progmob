using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UTS_72230635.Shared.DTO;

namespace UTS_72230635.Shared.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllAsync(string? search = null);
        Task<CourseDto?> GetByIdAsync(int id);
        Task AddAsync(CourseDto course);
        Task UpdateAsync(CourseDto course);
        Task DeleteAsync(int id);
    }
}
