using Microsoft.AspNetCore.Mvc;

namespace GalagaAPI.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("Hello, Galaga API is running!");
}