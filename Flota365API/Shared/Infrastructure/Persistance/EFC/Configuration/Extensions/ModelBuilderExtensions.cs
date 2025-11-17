using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata; // Necesario para manipular metadatos como Tablas y Columnas

namespace FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration.Extensions;

/// <summary>
/// Extension methods for ModelBuilder to apply shared conventions and configurations.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Applies a snake_case naming convention to all tables, columns, keys and indexes.
    /// </summary>
    public static void UseSnakeCaseNamingConvention(this ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            // 1. Convertir nombres de Tablas
            var tableName = entity.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
            {
                entity.SetTableName(tableName.ToSnakeCase());
            }

            // 2. Convertir nombres de Columnas (Propiedades)
            foreach (var property in entity.GetProperties())
            {
                var columnName = property.GetColumnName();
                if (!string.IsNullOrEmpty(columnName))
                {
                    property.SetColumnName(columnName.ToSnakeCase());
                }
            }

            // 3. Convertir nombres de Llaves Foráneas (Foreign Keys)
            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var constraintName = foreignKey.GetConstraintName();
                if (!string.IsNullOrEmpty(constraintName))
                {
                    foreignKey.SetConstraintName(constraintName.ToSnakeCase());
                }
            }

            // 4. Convertir nombres de Índices
            foreach (var index in entity.GetIndexes())
            {
                var databaseName = index.GetDatabaseName();
                if (!string.IsNullOrEmpty(databaseName))
                {
                    index.SetDatabaseName(databaseName.ToSnakeCase());
                }
            }
        }
    }
}