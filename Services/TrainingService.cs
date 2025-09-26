using Prasunna.LLM.Services;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Prasunna.LLM.Services
{
    public class TrainingService
    {
        private readonly FileDiscoveryService _fileDiscoveryService;
        private readonly DataExtractorFactory _dataExtractorFactory;
        private readonly TrainingDataRepository _trainingDataRepository;
        private readonly ModelTrainerService _modelTrainerService;

        public TrainingService(
            FileDiscoveryService fileDiscoveryService,
            DataExtractorFactory dataExtractorFactory,
            TrainingDataRepository trainingDataRepository,
            ModelTrainerService modelTrainerService)
        {
            _fileDiscoveryService = fileDiscoveryService;
            _dataExtractorFactory = dataExtractorFactory;
            _trainingDataRepository = trainingDataRepository;
            _modelTrainerService = modelTrainerService;
        }

        public async Task StartTrainingAsync(string[] drives, string[] extensions)
        {
            HashSet<string> extensionsSet = new HashSet<string>(extensions);
            var files = _fileDiscoveryService.FindFiles(drives);
            await ProcessFilesAsync(files);

            _modelTrainerService.TrainModel();
        }

        public async Task ProcessFilesAsync(IEnumerable<string> files)
        {
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };
            var tasks = new ConcurrentBag<Task>();

            Parallel.ForEach(files, parallelOptions, file =>
            {
                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        var extractor = _dataExtractorFactory.GetExtractor(file);
                        var data = await extractor.ExtractDataAsync(file);
                        _trainingDataRepository.Add(data);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing file '{file}': {ex.Message}");
                    }
                }));
            });

            await Task.WhenAll(tasks);
        }
    }
}