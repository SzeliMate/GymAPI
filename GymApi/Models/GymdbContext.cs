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
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberLesson> MemberLessons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MemberLesson>().ToTable("memberlesson");

            modelBuilder.Entity<MemberLesson>()
                .HasKey(ml => new { ml.MemberId, ml.LessonId });

            modelBuilder.Entity<MemberLesson>()
                .HasOne(ml => ml.Member)
                .WithMany(m => m.MemberLessons)
                .HasForeignKey(ml => ml.MemberId);

            modelBuilder.Entity<MemberLesson>()
                .HasOne(ml => ml.Lesson)
                .WithMany();
        }
    }
}