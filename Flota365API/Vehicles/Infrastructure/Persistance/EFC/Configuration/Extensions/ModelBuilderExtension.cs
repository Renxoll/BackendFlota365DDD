using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace FlotaAPI.Vehicles.Infrastructure.Persistance.EFC.Configuration.Extensions;


public static class ModelBuilderExtensions
{
    public static void ApplyVehiclesConfiguration(this ModelBuilder builder)
    {
        // Vehicles Context

        builder.Entity<Vehicle>().HasKey(p => p.Id);
        builder.Entity<Vehicle>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Vehicle>().Property(p => p.LicensePlate).HasMaxLength(15).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.Brand).HasMaxLength(50);
        builder.Entity<Vehicle>().Property(p => p.Model).HasMaxLength(50);
        builder.Entity<Vehicle>().Property(p => p.Year).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.Mileage).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.Status).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.StatusName).HasMaxLength(20).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.FleetId).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.FleetName).HasMaxLength(100);
        builder.Entity<Vehicle>().Property(p => p.DriverId).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.DriverName).HasMaxLength(100);
        builder.Entity<Vehicle>().Property(p => p.LastServiceDate).IsRequired(false);
        builder.Entity<Vehicle>().Property(p => p.NextServiceDate).IsRequired(false);
        builder.Entity<Vehicle>().Property(p => p.CreatedAt).IsRequired();
        builder.Entity<Vehicle>().Property(p => p.UpdatedAt).IsRequired();

        // Ensure LicensePlate is unique (Optional, but highly recommended for Vehicles)
        builder.Entity<Vehicle>().HasIndex(p => p.LicensePlate).IsUnique();

        // If Vehicle had Value Objects, the mapping would go here:
        // builder.Entity<Vehicle>().OwnsOne(p => p.MyVO, ...);
    }
}