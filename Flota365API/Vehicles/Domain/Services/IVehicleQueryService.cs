using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Domain.Model.Queries;

namespace FlotaAPI.Vehicles.Domain.Services;

/// <summary>
/// Vehicle query service interface 
/// </summary>
public interface IVehicleQueryService
{
    /// <summary>
    /// Handle get all vehicles query 
    /// </summary>
    /// <param name="query">
    /// The <see cref="GetAllVehiclesQuery"/> query
    /// </param>
    /// <returns>
    /// A list of <see cref="Vehicle"/> objects
    /// </returns>
    Task<IEnumerable<Vehicle>> Handle(GetAllVehiclesQuery query);
    
    /// <summary>
    /// Handle get vehicle by id query 
    /// </summary>
    /// <param name="query">
    /// The <see cref="GetVehicleByIdQuery"/> query
    /// </param>
    /// <returns>
    /// A <see cref="Vehicle"/> object or null
    /// </returns>
    Task<Vehicle?> Handle(GetVehicleByIdQuery query);
    
    /// <summary>
    /// Handle get vehicle by license plate query 
    /// </summary>
    /// <param name="query">
    /// The <see cref="GetVehicleByLicensePlateQuery"/> query
    /// </param>
    /// <returns>
    /// A <see cref="Vehicle"/> object or null
    /// </returns>
    Task<Vehicle?> Handle(GetVehicleByLicensePlateQuery query);
}
