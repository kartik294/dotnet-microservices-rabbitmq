using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _userServiceBaseUrl;

    public OrdersController(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _userServiceBaseUrl = config["UserService:BaseUrl"]
            ?? throw new InvalidOperationException("UserService:BaseUrl missing");
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequestDto request
    )
    {
        var response = await _httpClient.GetAsync(
            $"{_userServiceBaseUrl}/api/users/{request.UserId}"
        );

        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("User not found");
        }

        var order = new OrderDto(
            101,
            request.UserId,
            "Created"
        );

        return Ok(order);
    }
}
