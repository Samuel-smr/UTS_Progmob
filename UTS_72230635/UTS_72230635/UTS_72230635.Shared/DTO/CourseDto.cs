using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTS_72230635.Shared.DTO
{
    public class CourseDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Level { get; set; } = string.Empty;

        // FK ke Trainer
        public int TrainerId { get; set; }

        // Optional: jika backend juga meng-include objek Trainer saat mengembalikan Course,
        // biarkan property ini agar frontend bisa menampilkan nama trainer langsung.
        public TrainerDto? Trainer { get; set; }
    }
}
