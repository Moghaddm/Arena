using Arena.Messaging.Abstractions;
using MassTransit;

namespace Arena.Messaging.Internals.MassTransit;

/// <inheritdoc cref="IBindConfigurator"/>
internal class MassTransitBindConfigurator(IRabbitMqExchangeToExchangeBindingConfigurator inner) : IBindConfigurator
{
    /// <inheritdoc cref="IBindConfigurator.SetExchangeType"/>
    public void SetExchangeType(string type)
    {
        inner.ExchangeType = type;
    }
}