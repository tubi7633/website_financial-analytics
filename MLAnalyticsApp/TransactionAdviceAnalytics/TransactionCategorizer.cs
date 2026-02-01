using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MLAnalyticsApp.TransactionAdviceAnalytics
{
    public class TransactionCategorizer
    {
        private static string _modelPath = "MLModels/transactionCategoryModel.zip";
        private PredictionEngine<TransactionData, TransactionPrediction> _predictionEngine;

        public void Train(string csvPath)
        {
            var mlContext = new MLContext();

            // Load data
            var data = mlContext.Data.LoadFromTextFile<TransactionData>(
                path: csvPath,
                hasHeader: true,
                separatorChar: ',');

            var splitData = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            // Pipeline: Convert label → key, featurize input, train, convert back
            var pipeline = mlContext.Transforms.Conversion
                .MapValueToKey("Label", nameof(TransactionData.Type))
                .Append(mlContext.Transforms.Text.FeaturizeText("Features", nameof(TransactionData.Category)))
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            // Train
            var model = pipeline.Fit(data);

            // Evaluate the model
            var predictions = model.Transform(splitData.TestSet);
            var metrics = mlContext.MulticlassClassification.Evaluate(predictions);

            Console.WriteLine($"MicroAccuracy: {metrics.MicroAccuracy:F2}");
            Console.WriteLine($"MacroAccuracy: {metrics.MacroAccuracy:F2}");
            Console.WriteLine($"LogLoss: {metrics.LogLoss:F2}");

            // Save model
            mlContext.Model.Save(model, data.Schema, _modelPath);
            Console.WriteLine("✅ Model saved to: " + _modelPath);
        }

        public TransactionCategorizer()
        {
            var mlContext = new MLContext();

            if (File.Exists(_modelPath))
            {
                var trainedModel = mlContext.Model.Load(_modelPath, out _);
                _predictionEngine = mlContext.Model.CreatePredictionEngine<TransactionData, TransactionPrediction>(trainedModel);
            }
        }

        public string PredictCategory(string category)
        {
            var input = new TransactionData { Category = category };
            var prediction = _predictionEngine.Predict(input);
            return prediction.PredictedCategory;
        }
    }
}
