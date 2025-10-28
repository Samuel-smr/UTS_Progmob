using System.ComponentModel.DataAnnotations;

namespace UTS_72230635.Backend.Model
{
    public class Trainer
    {
        [Key]
        public int TrainerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
