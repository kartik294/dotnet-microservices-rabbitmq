namespace PaymentService.DTOs;

public record PaymentResponseDto(
    string PaymentId,
    int OrderId,
    string Status
);