using GalagaAPI.Models;
using GalagaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GalagaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LevelsController : ControllerBase
    {
        private readonly LevelGenerator _generator = new();

        [HttpGet("{levelNumber}")]
        public ActionResult<Level> GetLevel(int levelNumber)
        {
            if (levelNumber <= 0) return BadRequest("Level number must be greater than 0.");

            var level = _generator.GenerateLevel(levelNumber);
            return Ok(level);
        }
    }
}