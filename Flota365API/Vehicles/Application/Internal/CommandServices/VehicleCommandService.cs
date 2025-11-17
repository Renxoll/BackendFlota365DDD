using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Domain.Repositories;
using FlotaAPI.Vehicles.Domain.Services;
using FlotaAPI.Shared.Domain.Repositories;

namespace FlotaAPI.Vehicles.Application.Internal.CommandServices;

/// <summary>
/// Vehicle command service 
/// </summary>
/// <param name="vehicleRepository">
/// Vehicle repository
/// </param>
/// <param name="unitOfWork">
/// Unit of work
/// </param>
public class VehicleCommandService(
    IVehicleRepository vehicleRepository,
    IUnitOfWork unitOfWork)
    : IVehicleCommandService
{
    /// <inheritdoc />
    public async Task<Vehicle?> Handle(CreateVehicleCommand command)
    {
        var vehicle = new Vehicle(command);
        try
        {
            await vehicleRepository.AddAsync(vehicle);
            await unitOfWork.CompleteAsync();
            return vehicle;
        }
        catch (Exception e)
        {
            // Log error
            Console.WriteLine($"Error creating vehicle: {e.Message}");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(AssignDriverCommand command)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(command.VehicleId);
        if (vehicle == null) return null;

        try
        {
            vehicle.AssignDriver(command.DriverId, command.DriverName);
            await unitOfWork.CompleteAsync();
            return vehicle;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error assigning driver: {e.Message}");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(SetServiceDateCommand command)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(command.VehicleId);
        if (vehicle == null) return null;

        try
        {
            vehicle.SetServiceDates(command.LastServiceDate, command.NextServiceDate);
            await unitOfWork.CompleteAsync();
            return vehicle;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error setting service dates: {e.Message}");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(UpdateMileageCommand command)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(command.VehicleId);
        if (vehicle == null) return null;

        try
        {
            vehicle.UpdateMileage(command.NewMileage);
            await unitOfWork.CompleteAsync();
            return vehicle;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error updating mileage: {e.Message}");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(UpdateStatusCommand command)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(command.VehicleId);
        if (vehicle == null) return null;

        try
        {
            vehicle.UpdateStatus(command.NewStatus, command.StatusName);
            await unitOfWork.CompleteAsync();
            return vehicle;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error updating status: {e.Message}");
            return null;
        }
    }
}
