namespace FlotaAPI.Shared.Application.Internal.EventHandlers;
using FlotaAPI.Shared.Domain.Model.Events;
using MediatR;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{

}