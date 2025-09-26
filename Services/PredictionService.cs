using Microsoft.ML;

namespace Prasunna.LLM.Services
{
    public class PredictionService
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;

        public PredictionService()
        {
            _mlContext = new MLContext();
            _model = _mlContext.Model.Load("model.zip", out _);
        }

        public Prediction Predict(string text)
        {
            var predictionEngine = _mlContext.Model.CreatePredictionEngine<TextData, Prediction>(_model);
            return predictionEngine.Predict(new TextData { Text = text });
        }
    }

    public class Prediction
    {
        public bool PredictedLabel { get; set; }
    }
}