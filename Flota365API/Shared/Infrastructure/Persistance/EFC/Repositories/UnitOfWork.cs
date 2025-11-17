using FlotaAPI.Shared.Domain.Repositories;
using FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration;
using System.Threading.Tasks;

namespace FlotaAPI.Shared.Infrastructure.Persistance.EFC.Repositories;

/// <summary>
/// Implementation of the Unit of Work pattern using the Entity Framework Core DbContext.
/// </summary>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    // El constructor recibe el contexto de la base de datos a través de la inyección de dependencias
    private readonly AppDbContext _context = context;

    /// <inheritdoc />
    /// <summary>
    /// Commits all changes made in the context to the database as a single transaction.
    /// </summary>
    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}