using PaymentApi.Models;
using PaymentApi.Strategies;

namespace PaymentApi.Factories;

/// <summary>Resolves the correct payment strategy for a method (already wrapped with common concerns).</summary>
public interface IPaymentStrategyFactory
{
    IPaymentStrategy Resolve(PaymentMethod method);
}
