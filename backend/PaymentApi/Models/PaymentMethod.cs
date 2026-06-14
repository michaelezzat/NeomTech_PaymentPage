namespace PaymentApi.Models;

/// <summary>
/// Supported payment methods. Adding a new one is intentionally a single-line change here,
/// plus one new strategy class and one DI registration line in Program.cs (Open/Closed Principle).
/// </summary>
public enum PaymentMethod
{
    VisaMaster,
    Sadad,
    Tabby,
    ApplePay
}
