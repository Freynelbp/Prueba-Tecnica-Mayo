using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBack.Application.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PruebaTecnicaBack.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Esta propiedad representa tu tabla 'Reservations' en la base de datos 'PruebaTecnica'
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Pendiente");
            });
        }
    }
}