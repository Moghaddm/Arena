using Arena.Messaging.Abstractions;
using MassTransit;

namespace Arena.Messaging.Internals.MassTransit;

/// <inheritdoc cref="IMessagingRegistrationContext"/>
internal class MassTransitRegistrationContext(IBusRegistrationContext inner) : IMessagingRegistrationContext
{
    internal readonly IBusRegistrationContext Inner = inner;
}