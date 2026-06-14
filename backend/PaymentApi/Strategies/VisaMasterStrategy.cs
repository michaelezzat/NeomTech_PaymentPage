using System.Text.Json.Nodes;
using PaymentApi.Models;

namespace PaymentApi.Strategies;

/// <summary>Visa/Master request shape: { cardNo, amount }.</summary>
public class VisaMasterStrategy : IPaymentStrategy
{
    public PaymentMethod Method => PaymentMethod.VisaMaster;

    public JsonObject BuildRequest(PaymentInput input) => new()
    {
        ["cardNo"] = input.CardNo,
        ["amount"] = input.Amount
    };
}
