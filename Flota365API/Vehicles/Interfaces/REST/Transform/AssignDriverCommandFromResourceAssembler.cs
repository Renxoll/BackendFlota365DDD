using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;

namespace FlotaAPI.Vehicles.Interfaces.REST.Transform;

/// <summary>
/// Assembler to create an AssignDriverCommand from a resource
/// </summary>
public static class AssignDriverCommandFromResourceAssembler
{
    /// <summary>
    /// Creates an AssignDriverCommand from a resource
    /// </summary>
    public static AssignDriverCommand ToCommandFromResource(int vehicleId, AssignDriverResource resource)
    {
        return new AssignDriverCommand(
            vehicleId,
            resource.DriverId,
            resource.DriverName
        );
    }
}