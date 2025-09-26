using System.IO;
using System.Threading.Tasks;
using Prasunna.LLM.Services.Interfaces;

namespace Prasunna.LLM.Services.Extractors
{
    public class TextDataExtractor : IDataExtractor
    {
        public bool CanExtract(string filePath)
        {
            return Path.GetExtension(filePath).Equals(".txt", System.StringComparison.OrdinalIgnoreCase);
        }

        public async Task<string> ExtractDataAsync(string filePath)
        {
            return await File.ReadAllTextAsync(filePath);
        }
    }
}