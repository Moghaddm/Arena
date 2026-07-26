using Arena.Abstractions;
using MassTransit;

namespace Arena.Internals.MassTransit;

/// <inheritdoc cref="IBindConfigurator"/>
internal class MassTransitBindConfigurator(IRabbitMqExchangeToExchangeBindingConfigurator inner) : IBindConfigurator
{
    /// <inheritdoc cref="IBindConfigurator.SetExchangeType"/>
    public void SetExchangeType(string type)
    {
        inner.ExchangeType = type;
    }
}