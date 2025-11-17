namespace FlotaAPI.Vehicles.Interfaces.REST.Resources;

/// <summary>
/// Resource for updating the vehicle mileage.
/// </summary>
/// <param name="NewMileage">
/// The new mileage value.
/// </param>
public record UpdateMileageResource(int NewMileage);