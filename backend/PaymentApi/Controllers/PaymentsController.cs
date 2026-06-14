using Microsoft.AspNetCore.Mvc;
using PaymentApi.Factories;
using PaymentApi.Models;

namespace PaymentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentStrategyFactory _factory;

    public PaymentsController(IPaymentStrategyFactory factory) => _factory = factory;

    /// <summary>
    /// Builds the provider-specific JSON request for the chosen payment method.
    /// The response intentionally returns the built request so the distinct per-method shapes
    /// (plus the common "language" parameter injected by the decorator) are visible to the caller.
    /// </summary>
    [HttpPost]
    public IActionResult CreateRequest([FromBody] PaymentInput input)
    {
        var strategy = _factory.Resolve(input.Method);
        var request = strategy.BuildRequest(input);

        return Ok(new
        {
            method = input.Method.ToString(),
            request
        });
    }

    /// <summary>Lists the supported methods so the UI can build its dropdown dynamically.</summary>
    [HttpGet("methods")]
    public IActionResult GetMethods() =>
        Ok(Enum.GetNames<PaymentMethod>());
}
