using AiTaskPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using DomainTask = AiTaskPlatform.Domain.Entities.Task; 

namespace AiTaskPlatform.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<DomainTask> Tasks { get; set; }
        public DbSet<SubTask> SubTasks { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .OwnsOne(u => u.Email, email =>
                {
                    email.Property(e => e.Value).HasColumnName("Email").IsRequired();
                    email.HasIndex(e => e.Value).IsUnique();
                });

            modelBuilder.Entity<DomainTask>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.HasIndex(t => t.DeadLine);

                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(t => t.SubTasks)
                      .WithOne()
                      .HasForeignKey(s => s.TaskId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Recommendation>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.HasOne<DomainTask>()
                      .WithMany()
                      .HasForeignKey(r => r.TaskId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Notification>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(n => n.UserId);
        }
    }
}