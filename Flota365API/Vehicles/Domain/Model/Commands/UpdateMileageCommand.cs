namespace FlotaAPI.Vehicles.Domain.Model.Commands;

/// <summary>
/// Update mileage command
/// </summary>
/// <param name="VehicleId">
/// The vehicle id
/// </param>
/// <param name="NewMileage">
/// The new mileage value
/// </param>
public record UpdateMileageCommand(int VehicleId, int NewMileage);
