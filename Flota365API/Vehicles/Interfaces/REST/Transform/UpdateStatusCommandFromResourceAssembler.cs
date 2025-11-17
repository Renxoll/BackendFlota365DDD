using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;

namespace FlotaAPI.Vehicles.Interfaces.REST.Transform;

/// <summary>
/// Assembler to create an UpdateStatusCommand from a resource
/// </summary>
public static class UpdateStatusCommandFromResourceAssembler
{
    /// <summary>
    /// Creates an UpdateStatusCommand from a resource
    /// </summary>
    public static UpdateStatusCommand ToCommandFromResource(int vehicleId, UpdateStatusResource resource)
    {
        return new UpdateStatusCommand(
            vehicleId,
            resource.NewStatus,
            resource.StatusName
        );
    }
}