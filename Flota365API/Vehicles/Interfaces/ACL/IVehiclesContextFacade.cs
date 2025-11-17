using FlotaAPI.Vehicles.Domain.Model.Aggregates;

namespace FlotaAPI.Vehicles.Interfaces.ACL;

/// <summary>
/// ACL Facade Interface for the Vehicles Context.
/// </summary>
public interface IVehiclesContextFacade
{
    /// <summary>
    /// Creates a new Vehicle and returns its Id.
    /// </summary>
    Task<int> CreateVehicle(string licensePlate, string brand, string model, int year, int mileage,
        int fleetId, string fleetName);

    /// <summary>
    /// Fetches a Vehicle Id by its License Plate.
    /// </summary>
    Task<int> FetchVehicleIdByLicensePlate(string licensePlate);

    /// <summary>
    /// Fetches Vehicle details by Id.
    /// </summary>
    Task<Vehicle?> FetchVehicleById(int vehicleId);
}