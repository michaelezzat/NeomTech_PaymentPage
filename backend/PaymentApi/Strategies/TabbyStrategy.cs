using System.Text.Json.Nodes;
using PaymentApi.Models;

namespace PaymentApi.Strategies;

/// <summary>Tabby request shape: { mobileNumber, amount }.</summary>
public class TabbyStrategy : IPaymentStrategy
{
    public PaymentMethod Method => PaymentMethod.Tabby;

    public JsonObject BuildRequest(PaymentInput input) => new()
    {
        ["mobileNumber"] = input.MobileNumber,
        ["amount"] = input.Amount
    };
}
