namespace FlotaAPI.Vehicles.Domain.Model.ValueObjects;

/// <summary>
/// Represents the license plate of a vehicle as a Value Object (VO).
/// Immutability and structural equality are provided by the C# 'record' type.
/// </summary>
public record LicensePlate
{
    // Propiedad inmutable que define el VO.
    public string Value { get; }

    /// <summary>
    /// Constructor privado para forzar el uso del método de fábrica, asegurando la validación.
    /// </summary>
    /// <param name="value">The validated license plate string.</param>
    private LicensePlate(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Static factory method to create a new, validated LicensePlate instance.
    /// Encapsulates validation logic.
    /// </summary>
    /// <param name="licensePlate">The raw license plate string.</param>
    /// <returns>A new LicensePlate instance.</returns>
    /// <exception cref="ArgumentException">Thrown if the license plate is invalid.</exception>
    public static LicensePlate Create(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            throw new ArgumentException("License plate cannot be empty.", nameof(licensePlate));
        }

        var formattedPlate = licensePlate.Trim().ToUpper();

        // Regla de Negocio: Longitud de la matrícula.
        if (formattedPlate.Length is < 5 or > 15)
        {
            throw new ArgumentException("License plate must be between 5 and 15 characters.", nameof(licensePlate));
        }

        return new LicensePlate(formattedPlate);
    }

    // Sobreescribe ToString para facilitar el logging y la visualización.
    public override string ToString() => Value;
}