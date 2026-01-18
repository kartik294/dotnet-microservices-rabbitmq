using Microsoft.AspNetCore.Mvc;
using PaymentService.DTOs;
using PaymentService.Messaging;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    [HttpPost]
    public IActionResult CreatePayment(
        [FromBody] CreatePaymentRequestDto request
    )
    {
        var paymentEvent = new PaymentCompletedEvent
        {
            PaymentId = Guid.NewGuid().ToString(),
            OrderId = request.OrderId,
            Amount = request.Amount,
            Status = "SUCCESS"
        };

        var publisher = new RabbitMqPublisher();
        publisher.Publish(paymentEvent);

        return Ok(new
        {
            message = "Payment processed & event published"
        });
    }
}
