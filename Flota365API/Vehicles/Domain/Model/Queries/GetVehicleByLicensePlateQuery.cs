namespace FlotaAPI.Vehicles.Domain.Model.Queries;

/// <summary>
/// Get vehicle by license plate query 
/// </summary>
/// <param name="LicensePlate">
/// The license plate of the vehicle
/// </param>
public record GetVehicleByLicensePlateQuery(string LicensePlate);
