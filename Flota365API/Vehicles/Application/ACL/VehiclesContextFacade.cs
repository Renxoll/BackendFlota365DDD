using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Domain.Model.Queries;
using FlotaAPI.Vehicles.Domain.Services;
using FlotaAPI.Vehicles.Interfaces.ACL;

namespace FlotaAPI.Vehicles.Application.ACL;

/// <summary>
/// Vehicles Context Facade Implementation. It acts as an Anti-Corruption Layer (ACL)
/// providing a simplified interface for other contexts to interact with Vehicles.
/// </summary>
public class VehiclesContextFacade(
    IVehicleCommandService vehicleCommandService,
    IVehicleQueryService vehicleQueryService
    ) : IVehiclesContextFacade
{
    /// <summary>
    /// Creates a new Vehicle and returns its Id.
    /// </summary>
    public async Task<int> CreateVehicle(string licensePlate, string brand, string model, int year, int mileage,
        int fleetId, string fleetName)
    {
        var createVehicleCommand = new CreateVehicleCommand(licensePlate, brand, model, year, mileage, fleetId, fleetName);
        var vehicle = await vehicleCommandService.Handle(createVehicleCommand);
        return vehicle?.Id ?? 0;
    }

    /// <summary>
    /// Fetches a Vehicle Id by its License Plate.
    /// </summary>
    public async Task<int> FetchVehicleIdByLicensePlate(string licensePlate)
    {
        var getVehicleByLicensePlateQuery = new GetVehicleByLicensePlateQuery(licensePlate);
        var vehicle = await vehicleQueryService.Handle(getVehicleByLicensePlateQuery);
        return vehicle?.Id ?? 0;
    }

    /// <summary>
    /// Fetches Vehicle details by Id.
    /// </summary>
    public async Task<Vehicle?> FetchVehicleById(int vehicleId)
    {
        var getVehicleByIdQuery = new GetVehicleByIdQuery(vehicleId);
        return await vehicleQueryService.Handle(getVehicleByIdQuery);
    }
}