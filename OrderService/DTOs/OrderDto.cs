namespace OrderService.DTOs;

public record OrderDto(
    int OrderId,
    int UserId,
    string Status
);
