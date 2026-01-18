using Microsoft.AspNetCore.Mvc;
using UserService.DTOs;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = new UserDto(
            id,
            "Kartik",
            "kartikgeu@gmail.com"
        );

        return Ok(user);
    }
}
