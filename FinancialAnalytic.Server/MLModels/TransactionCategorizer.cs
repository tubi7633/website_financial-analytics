using Microsoft.ML;
using Microsoft.ML.Data;
using MLAnalyticsApp.TransactionAdviceAnalytics;

namespace FinancialAnalytic.Server.MLModels
{
    public class TransactionCategorizer
    {
        private readonly PredictionEngine<TransactionData, TransactionPrediction> _predictionEngine;

        public TransactionCategorizer()
        {
            var mlContext = new MLContext();
            var model = mlContext.Model.Load("MLModels/TransactionCategoryModel.zip", out _);
            _predictionEngine = mlContext.Model.CreatePredictionEngine<TransactionData, TransactionPrediction>(model);
        }

        public string PredictCategory(string transactionName)
        {
            var input = new TransactionData { Category = transactionName };
            var prediction = _predictionEngine.Predict(input);
            return prediction.PredictedCategory;
        }
    }

}
