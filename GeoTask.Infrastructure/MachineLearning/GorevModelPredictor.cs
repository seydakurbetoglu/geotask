using Microsoft.ML;

namespace GeoTask.Infrastructure.MachineLearning
{
    public class GorevModelPredictor
    {
        private const float GuvenEsigi = 0.80f;

        private readonly MLContext _mlContext;
        private readonly PredictionEngine<GorevModelInput, GorevModelOutput> _predictionEngine;

        public GorevModelPredictor(string modelYolu)
        {
            _mlContext = new MLContext();

            var model = _mlContext.Model.Load(
                modelYolu,
                out _);

            _predictionEngine =
                _mlContext.Model.CreatePredictionEngine<GorevModelInput, GorevModelOutput>(model);
        }

        public GorevModelOutput TahminEt(string metin)
        {
            var input = new GorevModelInput
            {
                Metin = metin
            };

            return _predictionEngine.Predict(input);
        }

        public float GuvenSkoruHesapla(GorevModelOutput sonuc)
        {
            if (sonuc.Score == null || sonuc.Score.Length == 0)
                return 0;

            return sonuc.Score.Max();
        }

        public bool YerelModelKullanilabilirMi(GorevModelOutput sonuc)
        {
            var guvenSkoru = GuvenSkoruHesapla(sonuc);

            return guvenSkoru >= GuvenEsigi;
        }
    }
}