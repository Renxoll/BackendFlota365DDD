using Cortex.Mediator.Commands;
using System.Threading;
using System.Threading.Tasks;

namespace FlotaAPI.Shared.Infrastructure.Mediator.Cortex.Configuration;

public class LoggingCommandBehavior<TCommand>
    : ICommandPipelineBehavior<TCommand> where TCommand : ICommand
{
    public async Task Handle(
        TCommand command,
        global::Cortex.Mediator.Commands.CommandHandlerDelegate next,
        CancellationToken ct)
    {
        // TODO: agregar logging real antes y después si lo necesitas
        await next();
    }
}
