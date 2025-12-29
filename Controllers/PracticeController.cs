using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Azure_Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PracticeController : ControllerBase
    {
        private readonly ILogger<PracticeController> _logger;
        private readonly IConfiguration _config;
        public PracticeController(ILogger<PracticeController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        [HttpGet("health")]
        public ActionResult<string> GetHealth()
        {
            return Ok("API is up and running");
        }

        [HttpGet]
        [Route("employees")]
        public ActionResult<IEnumerable<object>> GetEmployees()
        {
            _logger.LogInformation("Employees endpoint hit");
            return Ok(
                new[]
                {
                   new { Id = 1, Name = "John" },
                   new { Id = 2, Name = "Jane" }
                }
            );
        }

        [HttpGet("env")]
        public ActionResult<string> GetEnv()
        {
            return Ok(new
            {
                Environment = _config["ASPNETCORE_ENVIRONMENT"]
            });
        }
    }
}
