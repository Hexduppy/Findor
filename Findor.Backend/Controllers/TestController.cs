using Microsoft.AspNetCore.Mvc;

namespace Findor.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { 
                status = "OK", 
                message = "C# Backend is running!",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("popular-cuisines")]
        public IActionResult GetPopularCuisines()
        {
            var cuisines = new[]
            {
                "Пицца", "Суши", "Бургеры", "Паста", "Стейки"
            };
            
            return Ok(cuisines);
        }
    }
}
