namespace FlotaAPI.Vehicles.Interfaces.REST.Resources;

/// <summary>
/// Resource for setting service dates for a vehicle.
/// </summary>
/// <param name="LastServiceDate">
/// The last service date.
/// </param>
/// <param name="NextServiceDate">
/// The next service date.
/// </param>
public record SetServiceDateResource(DateTime? LastServiceDate, DateTime? NextServiceDate);