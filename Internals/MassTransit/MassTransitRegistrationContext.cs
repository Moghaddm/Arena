using Arena.Abstractions;
using MassTransit;

namespace Arena.Internals.MassTransit;

/// <inheritdoc cref="IMessagingRegistrationContext"/>
internal class MassTransitRegistrationContext(IBusRegistrationContext inner) : IMessagingRegistrationContext
{
    internal readonly IBusRegistrationContext Inner = inner;
}