using Microsoft.AspNetCore.Mvc;

namespace Employee.Host.Controllers;

[ApiController]
[Route("")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Api-Employee");
    }
}