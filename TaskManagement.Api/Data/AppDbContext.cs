using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Title = "Learn Clean Architecture", Description = "Study how to build clean .NET apps", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-2) },
                new TaskItem { Id = 2, Title = "Build Task App", Description = "Implement frontend and backend", IsCompleted = false, CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
