using Microsoft.ML;
using System.Collections.Generic;
using System.Linq;

namespace Prasunna.LLM.Services
{
    public class ModelTrainerService
    {
        private readonly TrainingDataRepository _trainingDataRepository;
        private readonly MLContext _mlContext;

        public ModelTrainerService(TrainingDataRepository trainingDataRepository)
        {
            _trainingDataRepository = trainingDataRepository;
            _mlContext = new MLContext();
        }

        public void TrainModel()
        {
            var data = _trainingDataRepository.GetAll();
            if (!data.Any())
            {
                return;
            }

            var trainingData = data.Select(text => new TextData { Text = text }).ToList();
            var dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

            var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(TextData.Text))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression());

            var model = pipeline.Fit(dataView);

            _mlContext.Model.Save(model, dataView.Schema, "model.zip");
        }
    }

    public class TextData
    {
        public string Text { get; set; }
    }
}