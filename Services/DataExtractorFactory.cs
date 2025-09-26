using System;
using System.Collections.Generic;
using System.Linq;
using Prasunna.LLM.Services.Interfaces;

namespace Prasunna.LLM.Services
{
    public class DataExtractorFactory
    {
        private readonly IEnumerable<IDataExtractor> _extractors;

        public DataExtractorFactory(IEnumerable<IDataExtractor> extractors)
        {
            _extractors = extractors;
        }

        public IDataExtractor GetExtractor(string filePath)
        {
            var extractor = _extractors.FirstOrDefault(e => e.CanExtract(filePath));
            if (extractor == null)
            {
                throw new NotSupportedException($"File type not supported for: {filePath}");
            }
            return extractor;
        }
    }
}