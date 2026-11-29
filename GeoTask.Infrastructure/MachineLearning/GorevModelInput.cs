using Microsoft.ML.Data;

namespace GeoTask.Infrastructure.MachineLearning
{
    public class GorevModelInput
    {
        [LoadColumn(0)]
        public string Metin { get; set; } = string.Empty;

        [LoadColumn(1)]
        public string Kategori { get; set; } = string.Empty;
    }
}