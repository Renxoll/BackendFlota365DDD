namespace FlotaAPI.Vehicles.Interfaces.REST.Resources;

/// <summary>
/// Resource for assigning a driver to a vehicle.
/// </summary>
/// <param name="DriverId">
/// The driver id.
/// </param>
/// <param name="DriverName">
/// The driver name.
/// </param>
public record AssignDriverResource(int DriverId, string DriverName);