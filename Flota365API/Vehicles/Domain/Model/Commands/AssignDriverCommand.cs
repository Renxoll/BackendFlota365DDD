namespace FlotaAPI.Vehicles.Domain.Model.Commands;

/// <summary>
/// Assign driver command
/// </summary>
/// <param name="VehicleId">
/// The vehicle id
/// </param>
/// <param name="DriverId">
/// The driver id
/// </param>
/// <param name="DriverName">
/// The driver name
/// </param>
public record AssignDriverCommand(int VehicleId, int DriverId, string DriverName);
