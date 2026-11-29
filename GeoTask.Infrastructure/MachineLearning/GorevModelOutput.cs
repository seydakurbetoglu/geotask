using Microsoft.ML.Data;

namespace GeoTask.Infrastructure.MachineLearning
{
    public class GorevModelOutput
    {
        [ColumnName("PredictedLabel")]
        public string TahminEdilenKategori { get; set; } = string.Empty;

        public float[] Score { get; set; } = Array.Empty<float>();
    }
}