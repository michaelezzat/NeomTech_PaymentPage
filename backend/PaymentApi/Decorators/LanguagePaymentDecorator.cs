using System.Text.Json.Nodes;
using PaymentApi.Models;
using PaymentApi.Strategies;

namespace PaymentApi.Decorators;

/// <summary>
/// Decorator that wraps ANY IPaymentStrategy and injects the common "language" parameter into the
/// built request. This is the answer to "add language to all requests without editing each payment
/// request": the common concern lives in exactly one place and applies to every method — present and
/// future. Adding more common parameters later means editing only this class.
/// </summary>
public class LanguagePaymentDecorator : IPaymentStrategy
{
    private readonly IPaymentStrategy _inner;

    public LanguagePaymentDecorator(IPaymentStrategy inner) => _inner = inner;

    public PaymentMethod Method => _inner.Method;

    public JsonObject BuildRequest(PaymentInput input)
    {
        var request = _inner.BuildRequest(input);
        request["language"] = input.Language;
        return request;
    }
}
