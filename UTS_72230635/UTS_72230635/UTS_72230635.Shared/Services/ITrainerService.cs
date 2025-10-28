using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UTS_72230635.Shared.DTO;

namespace UTS_72230635.Shared.Services
{
    public interface ITrainerService
    {
        Task<List<TrainerDto>> GetAllAsync(string? search = null);
        Task<TrainerDto?> GetByIdAsync(int id);
        Task AddAsync(TrainerDto trainer);
        Task UpdateAsync(TrainerDto trainer);
        Task DeleteAsync(int id);
    }
}
