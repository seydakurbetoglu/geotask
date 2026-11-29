using Microsoft.ML;
using Microsoft.ML.Data;

namespace GeoTask.Infrastructure.MachineLearning
{
    public class GorevModelTrainer
    {
        private readonly MLContext _mlContext;

        public GorevModelTrainer()
        {
            _mlContext = new MLContext(seed: 42);
        }

        public IDataView VeriSetiniYukle(string dosyaYolu)
        {
            return _mlContext.Data.LoadFromTextFile<GorevModelInput>(
                path: dosyaYolu,
                hasHeader: true,
                separatorChar: '\t');
        }

        public (IDataView TrainData, IDataView TestData) VeriyiBol(IDataView veri)
        {
            var bolunmusVeri = _mlContext.Data.TrainTestSplit(
                veri,
                testFraction: 0.20);

            return (bolunmusVeri.TrainSet, bolunmusVeri.TestSet);
        }

        public IEstimator<ITransformer> PipelineOlustur()
        {
            return _mlContext.Transforms.Conversion
                .MapValueToKey(
                    outputColumnName: "Label",
                    inputColumnName: nameof(GorevModelInput.Kategori))

                .Append(_mlContext.Transforms.Text
                    .FeaturizeText(
                        outputColumnName: "Features",
                        inputColumnName: nameof(GorevModelInput.Metin)))

                .Append(_mlContext.MulticlassClassification.Trainers
                    .SdcaMaximumEntropy(
                        labelColumnName: "Label",
                        featureColumnName: "Features"))

                .Append(_mlContext.Transforms.Conversion
                    .MapKeyToValue(
                        outputColumnName: "PredictedLabel",
                        inputColumnName: "PredictedLabel"));
        }

        public ITransformer ModeliEgit(
            IDataView trainData,
            IEstimator<ITransformer> pipeline)
        {
            return pipeline.Fit(trainData);
        }

        public MulticlassClassificationMetrics ModeliDegerlendir(
            ITransformer model,
            IDataView testData)
        {
            var tahminler = model.Transform(testData);

            return _mlContext.MulticlassClassification.Evaluate(
                tahminler,
                labelColumnName: "Label",
                predictedLabelColumnName: "PredictedLabel");
        }

        public void ModeliKaydet(
            ITransformer model,
            IDataView trainData,
            string modelYolu)
        {
            _mlContext.Model.Save(
                model,
                trainData.Schema,
                modelYolu);
        }
    }
}