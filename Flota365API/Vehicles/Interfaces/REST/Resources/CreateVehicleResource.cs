namespace FlotaAPI.Vehicles.Interfaces.REST.Resources;

/// <summary>
/// Resource for creating a new vehicle 
/// </summary>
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
/// The initial mileage of the vehicle
/// </param>
/// <param name="FleetId">
/// The fleet id to which the vehicle belongs
/// </param>
/// <param name="FleetName">
/// The fleet name to which the vehicle belongs
/// </param>
public record CreateVehicleResource(
    string LicensePlate,
    string Brand,
    string Model,
    int Year,
    int Mileage,
    int FleetId,
    string FleetName);
