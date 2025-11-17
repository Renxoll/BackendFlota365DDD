namespace FlotaAPI.Vehicles.Domain.Model.Commands;

/// <summary>
/// Set service dates command
/// </summary>
/// <param name="VehicleId">
/// The vehicle id
/// </param>
/// <param name="LastServiceDate">
/// The last service date
/// </param>
/// <param name="NextServiceDate">
/// The next service date
/// </param>
public record SetServiceDateCommand(int VehicleId, DateTime? LastServiceDate, DateTime? NextServiceDate);
