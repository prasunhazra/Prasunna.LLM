using Microsoft.AspNetCore.Mvc;
using Prasunna.LLM.Services;
using System.Threading.Tasks;

namespace Prasunna.LLM.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TrainingController : ControllerBase
    {
        private readonly TrainingService _trainingService;

        public TrainingController(TrainingService trainingService)
        {
            _trainingService = trainingService;
        }

        [HttpPost]
        public async Task<IActionResult> StartTraining([FromBody] TrainingRequest request)
        {
            await _trainingService.StartTrainingAsync(request.Drives, request.Extensions);
            return Ok("Training started.");
        }
    }

    public class TrainingRequest
    {
        public string[] Drives { get; set; }
        public string[] Extensions { get; set; }
    }
}