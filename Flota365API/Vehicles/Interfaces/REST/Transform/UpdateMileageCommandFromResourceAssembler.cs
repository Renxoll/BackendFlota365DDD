using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;

namespace FlotaAPI.Vehicles.Interfaces.REST.Transform;

/// <summary>
/// Assembler to create an UpdateMileageCommand from a resource
/// </summary>
public static class UpdateMileageCommandFromResourceAssembler
{
    /// <summary>
    /// Creates an UpdateMileageCommand from a resource
    /// </summary>
    public static UpdateMileageCommand ToCommandFromResource(int vehicleId, UpdateMileageResource resource)
    {
        return new UpdateMileageCommand(
            vehicleId,
            resource.NewMileage
        );
    }
}