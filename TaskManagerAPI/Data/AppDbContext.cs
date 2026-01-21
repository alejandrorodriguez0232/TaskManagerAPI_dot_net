using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<TaskItem> Tasks { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(e => e.Description)
                    .HasMaxLength(1000);
                
                entity.Property(e => e.Priority)
                    .HasMaxLength(10)
                    .HasDefaultValue("Medium");
                
                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");
                
                entity.Property(e => e.IsCompleted)
                    .HasDefaultValue(false);
                
                // Indexes for optimization
                entity.HasIndex(e => e.IsCompleted);
                entity.HasIndex(e => e.Priority);
                entity.HasIndex(e => e.CreatedAt);
            });
            
            // Seed initial data
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Configurar proyecto .NET",
                    Description = "Configurar la solución con Azure Functions",
                    Priority = "High",
                    IsCompleted = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Implementar CRUD básico",
                    Description = "Crear operaciones CRUD con Entity Framework",
                    Priority = "High",
                    IsCompleted = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new TaskItem
                {
                    Id = 3,
                    Title = "Agregar validaciones",
                    Description = "Implementar validaciones en los endpoints",
                    Priority = "Medium",
                    IsCompleted = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-5)
                },
                new TaskItem
                {
                    Id = 4,
                    Title = "Documentar API",
                    Description = "Crear documentación de los endpoints",
                    Priority = "Low",
                    IsCompleted = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-2)
                }
            );
        }
    }
}
