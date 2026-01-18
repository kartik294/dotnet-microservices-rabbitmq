namespace PaymentService.DTOs;

public class PaymentCompletedEvent
{
    public string PaymentId { get; set; } = default!;
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = default!;
}
