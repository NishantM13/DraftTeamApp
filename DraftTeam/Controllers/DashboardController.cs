using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    [Authorize]
    [HttpGet]
    public IActionResult GetDashboard()
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

        return Ok(new
        {
            message = "Welcome to Draft Team",
            username = User.Identity?.Name,
            userId
        });
    }
}