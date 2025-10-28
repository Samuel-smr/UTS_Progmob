using Microsoft.EntityFrameworkCore;
using UTS_72230635.Backend.Model;

namespace UTS_72230635.Backend.Data
{
    public class TrainingDbContext : DbContext
    {
        public TrainingDbContext(DbContextOptions<TrainingDbContext> options) : base(options) { }

        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}
