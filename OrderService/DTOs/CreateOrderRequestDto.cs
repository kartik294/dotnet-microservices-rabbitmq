namespace OrderService.DTOs;

public record CreateOrderRequestDto(
    int UserId,
    decimal Amount
);
