using System.Threading.Tasks;

namespace Prasunna.LLM.Services.Interfaces
{
    public interface IDataExtractor
    {
        bool CanExtract(string filePath);
        Task<string> ExtractDataAsync(string filePath);
    }
}