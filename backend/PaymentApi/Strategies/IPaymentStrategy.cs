using System.Text.Json.Nodes;
using PaymentApi.Models;

namespace PaymentApi.Strategies;

/// <summary>
/// Strategy contract. Each payment method implements this to produce its OWN JSON request shape.
/// Returning a JsonObject (rather than a fixed DTO) lets cross-cutting concerns — like the common
/// language parameter — be appended generically by a decorator without touching any strategy.
/// </summary>
public interface IPaymentStrategy
{
    /// <summary>The method this strategy handles. Used as the keyed-DI key.</summary>
    PaymentMethod Method { get; }

    /// <summary>Builds the provider-specific JSON request from the unified input.</summary>
    JsonObject BuildRequest(PaymentInput input);
}
