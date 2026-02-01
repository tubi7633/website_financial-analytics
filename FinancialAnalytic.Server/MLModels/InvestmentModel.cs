using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.IO;
using FinancialAnalytic.Shared.MLModels;

namespace FinancialAnalytic.Server.MLModels
{

    public class InvestmentPrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; }
    }

    public static class InvestmentModel
    {
        private static readonly string ModelPath = Path.Combine(AppContext.BaseDirectory, "MLModels", "InvestmentModel.zip");

        private static readonly Lazy<PredictionEngine<InvestmentInput, InvestmentPrediction>> PredictEngine =
            new(() => CreatePredictEngine(), true);

        private static PredictionEngine<InvestmentInput, InvestmentPrediction> CreatePredictEngine()
        {
            var mlContext = new MLContext();
            ITransformer mlModel = mlContext.Model.Load(ModelPath, out _);
            return mlContext.Model.CreatePredictionEngine<InvestmentInput, InvestmentPrediction>(mlModel);
        }

        public static string Predict(InvestmentInput input)
        {
            var prediction = PredictEngine.Value.Predict(input);
            return prediction.PredictedLabel;
        }
    }
}
