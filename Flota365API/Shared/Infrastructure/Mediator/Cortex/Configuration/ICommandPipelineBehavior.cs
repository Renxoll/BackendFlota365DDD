using Cortex.Mediator.Commands;

namespace FlotaAPI.Shared.Infrastructure.Mediator.Cortex.Configuration;

/// <summary>
/// Adaptador local que referencia la interfaz de pipeline de Cortex.Mediator.
/// </summary>
/// <typeparam name="TCommand">Tipo de comando que implementa Cortex.Mediator.Commands.ICommand</typeparam>
public interface ICommandPipelineBehavior<TCommand> : global::Cortex.Mediator.Commands.ICommandPipelineBehavior<TCommand>
    where TCommand : ICommand
{
}
