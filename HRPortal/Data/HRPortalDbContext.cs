using HRPortal.Models.DTOModels;
using HRPortal.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;

namespace HRPortal.Data
{
    public class HRPortalDbContext : DbContext
    {
        public HRPortalDbContext(DbContextOptions<HRPortalDbContext> options)
       : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<EmployeeExportView> EmployeeExportViews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");

                entity.HasKey(e => e.EmployeeID);

                // entity.HasKey(e => e.FullName).IsClustered(false);

                entity.Property(e => e.EmployeeID)
                .ValueGeneratedOnAdd();

                entity.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(e => e.Position)
                .IsRequired()
                .HasMaxLength(50);

                entity.Property(e => e.Department)
               .IsRequired()
               .HasMaxLength(50);

                entity.Property(e => e.HireDate)
                .IsRequired()
              .HasColumnType("date");

                entity.Property(e => e.Email)
                .HasMaxLength(100);

                entity.Property(e => e.Phone)
                .HasMaxLength(50);

                entity.Property(e => e.Salary)
                .HasColumnType("decimal(10,2)");

                entity.Property(e => e.FilePath)
                .HasMaxLength(260);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                
            });

            modelBuilder
            .Entity<EmployeeExportView>()
            .HasNoKey()
            .ToView("vw_EmployeesForExport"); // SQL View name
        }
    }
}
