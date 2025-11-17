namespace FlotaAPI.Vehicles.Domain.Model.Queries;

/// <summary>
/// Get vehicle by id query 
/// </summary>
/// <param name="VehicleId">
/// The unique identifier of the vehicle
/// </param>
public record GetVehicleByIdQuery(int VehicleId);
