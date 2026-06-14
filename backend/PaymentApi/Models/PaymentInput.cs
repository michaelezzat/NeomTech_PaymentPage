namespace PaymentApi.Models;

/// <summary>
/// The unified input the client sends. Each strategy reads only the fields relevant to it.
/// Method-specific fields are nullable; the common fields (Amount, Language) apply to every method.
/// </summary>
public class PaymentInput
{
    /// <summary>Which payment method to build the request for.</summary>
    public PaymentMethod Method { get; set; }

    /// <summary>Policy amount — common to every method.</summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Common parameter added to every outgoing request via the LanguagePaymentDecorator,
    /// without any payment strategy needing to know about it. Defaults to "en".
    /// </summary>
    public string Language { get; set; } = "en";

    // ----- Method-specific fields -----

    /// <summary>Visa/Master card number.</summary>
    public string? CardNo { get; set; }

    /// <summary>Sadad national ID.</summary>
    public string? NationalId { get; set; }

    /// <summary>Tabby mobile number.</summary>
    public string? MobileNumber { get; set; }

    /// <summary>ApplePay token (the demonstrating 4th method).</summary>
    public string? ApplePayToken { get; set; }
}
