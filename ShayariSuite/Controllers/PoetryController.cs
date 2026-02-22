using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShayariSuite.Services;

namespace ShayariSuite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PoetryController : ControllerBase
    {
        private readonly IPoetryService _poetryService;

        public PoetryController(IPoetryService poetryService)
        {
            _poetryService = poetryService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GeneratePoem([FromBody] Models.PoemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Topic) || string.IsNullOrWhiteSpace(request.Mood))
            {
                return BadRequest("Topic and Mood are required.");
            }
            var poem = await _poetryService.GeneratePoemAsync(request);
            return Ok(poem);
        }
    }
}
