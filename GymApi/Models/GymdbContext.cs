using GymApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Data
{
    public class GymdbContext : DbContext
    {
        public GymdbContext(DbContextOptions<GymdbContext> options) : base(options)
        {
        }

        public DbSet<Lessons> Lessons { get; set; }
    }
}