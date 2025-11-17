namespace FlotaAPI.Vehicles.Interfaces.REST.Resources;

/// <summary>
/// Vehicle resource for REST API 
/// </summary>
/// <param name="Id">
/// The unique identifier of the vehicle
/// </param>
/// <param name="LicensePlate">
/// The license plate of the vehicle
/// </param>
/// <param name="Brand">
/// The brand of the vehicle
/// </param>
/// <param name="Model">
/// The model of the vehicle
/// </param>
/// <param name="Year">
/// The year of the vehicle
/// </param>
/// <param name="Mileage">
/// The mileage of the vehicle
/// </param>
/// <param name="Status">
/// The status of the vehicle
/// </param>
/// <param name="StatusName">
/// The status name of the vehicle
/// </param>
/// <param name="FleetId">
/// The fleet id
/// </param>
/// <param name="FleetName">
/// The fleet name
/// </param>
/// <param name="DriverId">
/// The driver id
/// </param>
/// <param name="DriverName">
/// The driver name
/// </param>
/// <param name="LastServiceDate">
/// The last service date
/// </param>
/// <param name="NextServiceDate">
/// The next service date
/// </param>
public record VehicleResource(
    int Id,
    string LicensePlate,
    string Brand,
    string Model,
    int Year,
    int Mileage,
    int Status,
    string StatusName,
    int FleetId,
    string FleetName,
    int DriverId,
    string DriverName,
    DateTime? LastServiceDate,
    DateTime? NextServiceDate);
