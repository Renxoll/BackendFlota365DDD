using FlotaAPI.Vehicles.Domain.Model.Commands;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;

namespace FlotaAPI.Vehicles.Interfaces.REST.Transform;

/// <summary>
/// Assembler to create a CreateVehicleCommand from a resource 
/// </summary>
public static class CreateVehicleCommandFromResourceAssembler
{
    /// <summary>
    /// Create a CreateVehicleCommand from a resource 
    /// </summary>
    /// <param name="resource">
    /// The <see cref="CreateVehicleResource"/> resource to create the command from
    /// </param>
    /// <returns>
    /// The <see cref="CreateVehicleCommand"/> command created from the resource
    /// </returns>
    public static CreateVehicleCommand ToCommandFromResource(CreateVehicleResource resource)
    {
        return new CreateVehicleCommand(
            resource.LicensePlate,
            resource.Brand,
            resource.Model,
            resource.Year,
            resource.Mileage,
            resource.FleetId,
            resource.FleetName
        );
    }
}
