using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MisterTicket.Application.DTOs.Payment;
using MisterTicket.Application.Interfaces;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResultDto>> ProcessPayment([FromBody] CreatePaymentDto createPaymentDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var result = await _paymentService.ProcessPaymentAsync(createPaymentDto, userId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentDto>> GetPayment(int id)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(id);

        if (payment == null)
            return NotFound(new { message = "Paiement non trouvé" });

        return Ok(payment);
    }

    [HttpGet("reference/{reference}")]
    public async Task<ActionResult<PaymentDto>> GetPaymentByReference(string reference)
    {
        var payment = await _paymentService.GetPaymentByReferenceAsync(reference);

        if (payment == null)
            return NotFound(new { message = "Paiement non trouvé" });

        return Ok(payment);
    }
}
