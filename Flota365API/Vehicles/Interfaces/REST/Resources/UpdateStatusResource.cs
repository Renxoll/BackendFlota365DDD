namespace FlotaAPI.Vehicles.Interfaces.REST.Resources;

/// <summary>
/// Resource for updating the vehicle status.
/// </summary>
/// <param name="NewStatus">
/// The new status value (e.g., 1 = Active, 0 = Inactive).
/// </param>
/// <param name="StatusName">
/// The status name.
/// </param>
public record UpdateStatusResource(int NewStatus, string StatusName);