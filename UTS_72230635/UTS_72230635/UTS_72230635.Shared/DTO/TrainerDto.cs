using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTS_72230635.Shared.DTO
{
    public class TrainerDto
    {
        public int TrainerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
    }
}
