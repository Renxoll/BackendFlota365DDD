using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Domain.Model.Commands;

namespace FlotaAPI.Vehicles.Domain.Services;

/// <summary>
/// Vehicle command service interface 
/// </summary>
public interface IVehicleCommandService
{
    /// <summary>
    /// Handle create vehicle command 
    /// </summary>
    /// <param name="command">
    /// The <see cref="CreateVehicleCommand"/> command
    /// </param>
    /// <returns>
    /// The <see cref="Vehicle"/> object with the created vehicle
    /// </returns>
    Task<Vehicle?> Handle(CreateVehicleCommand command);
    
    /// <summary>
    /// Handle assign driver command 
    /// </summary>
    /// <param name="command">
    /// The <see cref="AssignDriverCommand"/> command
    /// </param>
    /// <returns>
    /// The updated <see cref="Vehicle"/> object
    /// </returns>
    Task<Vehicle?> Handle(AssignDriverCommand command);
    
    /// <summary>
    /// Handle set service date command 
    /// </summary>
    /// <param name="command">
    /// The <see cref="SetServiceDateCommand"/> command
    /// </param>
    /// <returns>
    /// The updated <see cref="Vehicle"/> object
    /// </returns>
    Task<Vehicle?> Handle(SetServiceDateCommand command);
    
    /// <summary>
    /// Handle update mileage command 
    /// </summary>
    /// <param name="command">
    /// The <see cref="UpdateMileageCommand"/> command
    /// </param>
    /// <returns>
    /// The updated <see cref="Vehicle"/> object
    /// </returns>
    Task<Vehicle?> Handle(UpdateMileageCommand command);
    
    /// <summary>
    /// Handle update status command 
    /// </summary>
    /// <param name="command">
    /// The <see cref="UpdateStatusCommand"/> command
    /// </param>
    /// <returns>
    /// The updated <see cref="Vehicle"/> object
    /// </returns>
    Task<Vehicle?> Handle(UpdateStatusCommand command);
}
