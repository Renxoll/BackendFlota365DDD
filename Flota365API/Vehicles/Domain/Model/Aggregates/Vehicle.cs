using FlotaAPI.Vehicles.Domain.Model.Commands;

namespace FlotaAPI.Vehicles.Domain.Model.Aggregates;

/// <summary>
/// Vehicle Aggregate Root 
/// </summary>
/// <remarks>
/// This class represents the Vehicle aggregate root.
/// It contains the properties and methods to manage vehicle information.
/// </remarks>
public partial class Vehicle
{
    public int Id { get; private set; }
    public string LicensePlate { get; private set; } = string.Empty;
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public int Year { get; private set; }
    public int Mileage { get; private set; }
    public int Status { get; private set; } = 1; // 1 = Active, 0 = Inactive
    public string StatusName { get; private set; } = "Active";
    public int FleetId { get; private set; }
    public string FleetName { get; private set; } = string.Empty;
    public int DriverId { get; private set; }
    public string DriverName { get; private set; } = string.Empty;
    public DateTime? LastServiceDate { get; private set; }
    public DateTime? NextServiceDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    protected Vehicle()
    {
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public Vehicle(string licensePlate, string brand, string model, int year, int mileage,
                    int fleetId, string fleetName)
    {
        LicensePlate = licensePlate;
        Brand = brand;
        Model = model;
        Year = year;
        Mileage = mileage;
        Status = 1;
        StatusName = "Active";
        FleetId = fleetId;
        FleetName = fleetName;
        DriverId = 0;
        DriverName = string.Empty;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public Vehicle(CreateVehicleCommand command)
    {
        LicensePlate = command.LicensePlate;
        Brand = command.Brand;
        Model = command.Model;
        Year = command.Year;
        Mileage = command.Mileage;
        Status = 1;
        StatusName = "Active";
        FleetId = command.FleetId;
        FleetName = command.FleetName;
        DriverId = 0;
        DriverName = string.Empty;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Assign a driver to the vehicle
    /// </summary>
    public void AssignDriver(int driverId, string driverName)
    {
        DriverId = driverId;
        DriverName = driverName;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Update vehicle status
    /// </summary>
    public void UpdateStatus(int newStatus, string statusName)
    {
        Status = newStatus;
        StatusName = statusName;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Update vehicle mileage
    /// </summary>
    public void UpdateMileage(int newMileage)
    {
        if (newMileage >= Mileage)
        {
            Mileage = newMileage;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Set service dates for the vehicle
    /// </summary>
    public void SetServiceDates(DateTime? lastServiceDate, DateTime? nextServiceDate)
    {
        LastServiceDate = lastServiceDate;
        NextServiceDate = nextServiceDate;
        UpdatedAt = DateTime.UtcNow;
    }
}
