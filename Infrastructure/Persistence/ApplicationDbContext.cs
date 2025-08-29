using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Prompt> Prompts { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = Guid.Parse("8e445865-a24d-4543-a6c6-9443d048cdb9"),
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEKg+QJyM/Edt7CwDGEm9pLcYvHGI4Q4LIv4Q1ZADzxw3RGrZj06Nx6XTJycn13tBEw==", // Password: Admin123!
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Id = Guid.Parse("9a47d7cd-d485-4b14-8e28-9d431857bcbd"),
                    Username = "user",
                    Email = "user@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEP8PQXHfK5hmZNUj8mX84m6h3HqCue/1CeHRsgQMnxYqqXxYrTbEEAMvKASqq1euiw==", // Password: User123!
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed Prompts
            modelBuilder.Entity<Prompt>().HasData(
                new Prompt
                {
                    Id = Guid.Parse("7c674b4f-06a1-42b4-8d0b-37ff31a7075f"),
                    Title = "Simple Text Generation",
                    Content = "Generate a paragraph about the importance of clean architecture in software development.",
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "admin"
                },
                new Prompt
                {
                    Id = Guid.Parse("5f5c8a5b-9b61-4b1e-a5e5-87267acc3dd8"),
                    Title = "Code Example",
                    Content = "Write a C# function to implement binary search algorithm.",
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "admin"
                }
            );
        }
    }
}
