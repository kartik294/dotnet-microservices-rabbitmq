namespace PaymentService.DTOs;

public record CreatePaymentRequestDto(
    int OrderId,
    decimal Amount
);