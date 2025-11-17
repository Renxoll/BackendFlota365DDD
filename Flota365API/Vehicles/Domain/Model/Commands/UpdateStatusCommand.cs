namespace FlotaAPI.Vehicles.Domain.Model.Commands;

/// <summary>
/// Update status command
/// </summary>
/// <param name="VehicleId">
/// The vehicle id
/// </param>
/// <param name="NewStatus">
/// The new status value (1 = Active, 0 = Inactive)
/// </param>
/// <param name="StatusName">
/// The status name
/// </param>
public record UpdateStatusCommand(int VehicleId, int NewStatus, string StatusName);
