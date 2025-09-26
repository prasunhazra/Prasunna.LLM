using Microsoft.AspNetCore.Mvc;
using Prasunna.LLM.Services;

namespace Prasunna.LLM.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly PredictionService _predictionService;

        public PredictionController(PredictionService predictionService)
        {
            _predictionService = predictionService;
        }

        [HttpPost]
        public IActionResult Predict([FromBody] PredictionRequest request)
        {
            var prediction = _predictionService.Predict(request.Text);
            return Ok(prediction);
        }
    }

    public class PredictionRequest
    {
        public string Text { get; set; }
    }
}