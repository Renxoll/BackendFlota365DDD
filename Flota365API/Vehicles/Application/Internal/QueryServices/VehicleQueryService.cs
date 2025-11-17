using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Domain.Model.Queries;
using FlotaAPI.Vehicles.Domain.Repositories;
using FlotaAPI.Vehicles.Domain.Services;

namespace FlotaAPI.Vehicles.Application.Internal.QueryServices;

/// <summary>
/// Vehicle query service 
/// </summary>
/// <param name="vehicleRepository">
/// Vehicle repository
/// </param>
public class VehicleQueryService(IVehicleRepository vehicleRepository) : IVehicleQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Vehicle>> Handle(GetAllVehiclesQuery query)
    {
        return await vehicleRepository.ListAsync();
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(GetVehicleByIdQuery query)
    {
        return await vehicleRepository.FindByIdAsync(query.VehicleId);
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(GetVehicleByLicensePlateQuery query)
    {
        return await vehicleRepository.FindByLicensePlateAsync(query.LicensePlate);
    }
}
