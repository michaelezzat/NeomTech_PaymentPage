using System.Text.Json.Nodes;
using PaymentApi.Models;

namespace PaymentApi.Strategies;

/// <summary>
/// ApplePay request shape: { token, amount }.
/// This is the demonstrating 4th method — note that adding it required ONLY this new file plus a
/// single registration line in Program.cs. No existing strategy, decorator, factory, or controller
/// changed. That is the Open/Closed Principle in action.
/// </summary>
public class ApplePayStrategy : IPaymentStrategy
{
    public PaymentMethod Method => PaymentMethod.ApplePay;

    public JsonObject BuildRequest(PaymentInput input) => new()
    {
        ["token"] = input.ApplePayToken,
        ["amount"] = input.Amount
    };
}
