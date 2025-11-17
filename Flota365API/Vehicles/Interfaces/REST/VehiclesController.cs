using System.Net.Mime;
using FlotaAPI.Vehicles.Domain.Model.Queries;
using FlotaAPI.Vehicles.Domain.Services;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;
using FlotaAPI.Vehicles.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FlotaAPI.Vehicles.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Vehicle Endpoints.")]
public class VehiclesController(
    IVehicleCommandService vehicleCommandService,
    IVehicleQueryService vehicleQueryService)
    : ControllerBase
{
    /// <summary>
    /// Get vehicle by id
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier</param>
    /// <returns>The vehicle resource</returns>
    [HttpGet("{vehicleId:int}")]
    [SwaggerOperation("Get Vehicle by Id", "Get a vehicle by its unique identifier.", OperationId = "GetVehicleById")]
    [SwaggerResponse(200, "The vehicle was found and returned.", typeof(VehicleResource))]
    [SwaggerResponse(404, "The vehicle was not found.")]
    public async Task<IActionResult> GetVehicleById(int vehicleId)
    {
        var getVehicleByIdQuery = new GetVehicleByIdQuery(vehicleId);
        var vehicle = await vehicleQueryService.Handle(getVehicleByIdQuery);
        if (vehicle is null) return NotFound();
        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return Ok(vehicleResource);
    }

    /// <summary>
    /// Create a new vehicle
    /// </summary>
    /// <param name="resource">The vehicle creation resource</param>
    /// <returns>The created vehicle resource</returns>
    [HttpPost]
    [SwaggerOperation("Create Vehicle", "Create a new vehicle.", OperationId = "CreateVehicle")]
    [SwaggerResponse(201, "The vehicle was created.", typeof(VehicleResource))]
    [SwaggerResponse(400, "The vehicle was not created.")]
    public async Task<IActionResult> CreateVehicle(CreateVehicleResource resource)
    {
        var createVehicleCommand = CreateVehicleCommandFromResourceAssembler.ToCommandFromResource(resource);
        var vehicle = await vehicleCommandService.Handle(createVehicleCommand);
        if (vehicle is null) return BadRequest();
        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return CreatedAtAction(nameof(GetVehicleById), new { vehicleId = vehicle.Id }, vehicleResource);
    }

    /// <summary>
    /// Get all vehicles
    /// </summary>
    /// <returns>List of all vehicles</returns>
    [HttpGet]
    [SwaggerOperation("Get All Vehicles", "Get all vehicles.", OperationId = "GetAllVehicles")]
    [SwaggerResponse(200, "The vehicles were found and returned.", typeof(IEnumerable<VehicleResource>))]
    [SwaggerResponse(404, "The vehicles were not found.")]
    public async Task<IActionResult> GetAllVehicles()
    {
        var getAllVehiclesQuery = new GetAllVehiclesQuery();
        var vehicles = await vehicleQueryService.Handle(getAllVehiclesQuery);
        var vehicleResources = vehicles.Select(VehicleResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(vehicleResources);
    }

    /// <summary>
    /// Get vehicle by license plate
    /// </summary>
    /// <param name="licensePlate">The vehicle license plate</param>
    /// <returns>The vehicle resource</returns>
    [HttpGet("by-license/{licensePlate}")]
    [SwaggerOperation("Get Vehicle by License Plate", "Get a vehicle by its license plate.", OperationId = "GetVehicleByLicensePlate")]
    [SwaggerResponse(200, "The vehicle was found and returned.", typeof(VehicleResource))]
    [SwaggerResponse(404, "The vehicle was not found.")]
    public async Task<IActionResult> GetVehicleByLicensePlate(string licensePlate)
    {
        var getVehicleByLicensePlateQuery = new GetVehicleByLicensePlateQuery(licensePlate);
        var vehicle = await vehicleQueryService.Handle(getVehicleByLicensePlateQuery);
        if (vehicle is null) return NotFound();
        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return Ok(vehicleResource);
    }


    /// <summary>
    /// Assign a driver to a vehicle
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier</param>
    /// <param name="resource">The driver assignment resource</param>
    /// <returns>The updated vehicle resource</returns>
    [HttpPut("{vehicleId:int}/driver")]
    [SwaggerOperation("Assign Driver", "Assign a driver to a specific vehicle.", OperationId = "AssignDriverToVehicle")]
    [SwaggerResponse(200, "The driver was assigned successfully.", typeof(VehicleResource))]
    [SwaggerResponse(400, "Invalid request body or business rule violation.")]
    [SwaggerResponse(404, "The vehicle was not found.")]
    public async Task<IActionResult> AssignDriver(int vehicleId, AssignDriverResource resource)
    {
        var command = AssignDriverCommandFromResourceAssembler.ToCommandFromResource(vehicleId, resource);
        var vehicle = await vehicleCommandService.Handle(command);

        if (vehicle is null && await vehicleQueryService.Handle(new GetVehicleByIdQuery(vehicleId)) == null)
            return NotFound($"Vehicle with ID {vehicleId} not found.");

        if (vehicle is null) return BadRequest("Error assigning driver (e.g., driver ID not found or internal error).");

        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return Ok(vehicleResource);
    }

    /// <summary>
    /// Update vehicle mileage
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier</param>
    /// <param name="resource">The mileage update resource</param>
    /// <returns>The updated vehicle resource</returns>
    [HttpPut("{vehicleId:int}/mileage")]
    [SwaggerOperation("Update Mileage", "Update the current mileage of a vehicle.", OperationId = "UpdateVehicleMileage")]
    [SwaggerResponse(200, "The mileage was updated successfully.", typeof(VehicleResource))]
    [SwaggerResponse(400, "Mileage value is lower than current mileage or invalid request.")]
    [SwaggerResponse(404, "The vehicle was not found.")]
    public async Task<IActionResult> UpdateMileage(int vehicleId, UpdateMileageResource resource)
    {
        var command = UpdateMileageCommandFromResourceAssembler.ToCommandFromResource(vehicleId, resource);
        var vehicle = await vehicleCommandService.Handle(command);

        if (vehicle is null && await vehicleQueryService.Handle(new GetVehicleByIdQuery(vehicleId)) == null)
            return NotFound($"Vehicle with ID {vehicleId} not found.");

        if (vehicle is null) return BadRequest("Error updating mileage (e.g., new mileage is less than current).");

        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return Ok(vehicleResource);
    }

    /// <summary>
    /// Set vehicle service dates
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier</param>
    /// <param name="resource">The service date resource</param>
    /// <returns>The updated vehicle resource</returns>
    [HttpPut("{vehicleId:int}/service-dates")]
    [SwaggerOperation("Set Service Dates", "Set the last and next service dates for a vehicle.", OperationId = "SetVehicleServiceDates")]
    [SwaggerResponse(200, "The service dates were set successfully.", typeof(VehicleResource))]
    [SwaggerResponse(404, "The vehicle was not found.")]
    public async Task<IActionResult> SetServiceDates(int vehicleId, SetServiceDateResource resource)
    {
        var command = SetServiceDateCommandFromResourceAssembler.ToCommandFromResource(vehicleId, resource);
        var vehicle = await vehicleCommandService.Handle(command);

        if (vehicle is null && await vehicleQueryService.Handle(new GetVehicleByIdQuery(vehicleId)) == null)
            return NotFound($"Vehicle with ID {vehicleId} not found.");

        if (vehicle is null) return BadRequest("Error setting service dates."); // Deberías agregar más manejo de errores en CommandService

        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return Ok(vehicleResource);
    }

    /// <summary>
    /// Update vehicle status
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier</param>
    /// <param name="resource">The status update resource</param>
    /// <returns>The updated vehicle resource</returns>
    [HttpPut("{vehicleId:int}/status")]
    [SwaggerOperation("Update Status", "Update the status (active/inactive/maintenance) of a vehicle.", OperationId = "UpdateVehicleStatus")]
    [SwaggerResponse(200, "The status was updated successfully.", typeof(VehicleResource))]
    [SwaggerResponse(400, "Invalid status value or status name.")]
    [SwaggerResponse(404, "The vehicle was not found.")]
    public async Task<IActionResult> UpdateStatus(int vehicleId, UpdateStatusResource resource)
    {
        var command = UpdateStatusCommandFromResourceAssembler.ToCommandFromResource(vehicleId, resource);
        var vehicle = await vehicleCommandService.Handle(command);

        if (vehicle is null && await vehicleQueryService.Handle(new GetVehicleByIdQuery(vehicleId)) == null)
            return NotFound($"Vehicle with ID {vehicleId} not found.");

        if (vehicle is null) return BadRequest("Error updating status.");

        var vehicleResource = VehicleResourceFromEntityAssembler.ToResourceFromEntity(vehicle);
        return Ok(vehicleResource);
    }
}
