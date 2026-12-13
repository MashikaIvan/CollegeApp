using CollegeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Specialty> Specialties => Set<Specialty>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Discipline> Disciplines => Set<Discipline>();
        public DbSet<DisciplineGroup> DisciplineGroups => Set<DisciplineGroup>();
        public DbSet<Grade> Grades => Set<Grade>();
        public DbSet<RUser> RUsers => Set<RUser>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<DisciplineGroup>()
              .HasIndex(dg => new { dg.DisciplineId, dg.GroupId })
              .IsUnique();

            mb.Entity<RUser>()
              .HasIndex(u => u.Login)
              .IsUnique();
        }
    }
}