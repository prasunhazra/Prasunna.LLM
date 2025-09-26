using System.Collections.Generic;

namespace Prasunna.LLM.Services
{
    public class TrainingDataRepository
    {
        private readonly List<string> _data = new List<string>();

        public void Add(string text)
        {
            _data.Add(text);
        }

        public IEnumerable<string> GetAll()
        {
            return _data;
        }
    }
}