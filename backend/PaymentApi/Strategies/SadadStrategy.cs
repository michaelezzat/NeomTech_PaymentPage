using System.Text.Json.Nodes;
using PaymentApi.Models;

namespace PaymentApi.Strategies;

/// <summary>Sadad request shape: { nationalId, amount }.</summary>
public class SadadStrategy : IPaymentStrategy
{
    public PaymentMethod Method => PaymentMethod.Sadad;

    public JsonObject BuildRequest(PaymentInput input) => new()
    {
        ["nationalId"] = input.NationalId,
        ["amount"] = input.Amount
    };
}
