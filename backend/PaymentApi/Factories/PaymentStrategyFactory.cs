using PaymentApi.Decorators;
using PaymentApi.Models;
using PaymentApi.Strategies;

namespace PaymentApi.Factories;

/// <summary>
/// Factory built on .NET 8 keyed DI. It resolves the strategy registered under the requested method
/// key, then wraps it with the LanguagePaymentDecorator so every returned strategy automatically
/// carries the common parameters. No switch statement — registration is the only place methods are
/// listed, so adding a method never touches this factory.
/// </summary>
public class PaymentStrategyFactory : IPaymentStrategyFactory
{
    private readonly IServiceProvider _serviceProvider;

    public PaymentStrategyFactory(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public IPaymentStrategy Resolve(PaymentMethod method)
    {
        var strategy = _serviceProvider.GetKeyedService<IPaymentStrategy>(method)
            ?? throw new NotSupportedException($"Payment method '{method}' is not supported.");

        // Decorate with cross-cutting concerns (common params) before handing it back.
        return new LanguagePaymentDecorator(strategy);
    }
}
