namespace NetReactBoilerplate.Domain.Events;

/// <summary>
/// Marker for domain events. Inherit from <see cref="Common.BaseEvent"/>
/// to be dispatchable through MediatR notifications.
/// </summary>
public interface IDomainEvent
{
}
