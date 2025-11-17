using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;

namespace FlotaAPI.Vehicles.Interfaces.REST.Transform;

/// <summary>
/// Assembler to create a SetServiceDateCommand from a resource
/// </summary>
public static class SetServiceDateCommandFromResourceAssembler
{
    /// <summary>
    /// Creates a SetServiceDateCommand from a resource
    /// </summary>
    public static SetServiceDateCommand ToCommandFromResource(int vehicleId, SetServiceDateResource resource)
    {
        return new SetServiceDateCommand(
            vehicleId,
            resource.LastServiceDate,
            resource.NextServiceDate
        );
    }
}