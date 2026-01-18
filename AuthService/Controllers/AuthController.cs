using Microsoft.AspNetCore.Mvc;
using AuthService.DTOs;
using System.Text.Json;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _userServiceBaseUrl;

    public AuthController(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _userServiceBaseUrl = config["UserService:BaseUrl"]
            ?? throw new InvalidOperationException("UserService:BaseUrl missing");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login()
    {
        var response = await _httpClient.GetAsync(
            $"{_userServiceBaseUrl}/api/users/1"
        );

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode(503, "UserService unavailable");
        }

        var userJson = await response.Content.ReadAsStringAsync();

        var user = JsonSerializer.Deserialize<UserDto>(
            userJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        var result = new LoginResponseDto(
            "fake-jwt-token",
            user!
        );

        return Ok(result);
    }
}
