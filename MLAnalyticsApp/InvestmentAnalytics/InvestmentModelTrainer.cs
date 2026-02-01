using Microsoft.ML;
using MLAnalyticsApp.InvestmentAnalytics;

namespace MLAnalyticsApp
{
    public class InvestmentModelTrainer
    {
        public static void TrainAndSaveModel(string inputDataPath, string outputPath)
        {
            var mlContext = new MLContext();

            //dump data
            /*
            var data = new List<InvestmentTrainingInput>
            {
                new InvestmentTrainingInput { MonthlyIncome = 6000, MonthlyExpenses = 4000, CurrentSavings = 500, InvestmentRecommendation = "FixedDeposit" },
                new InvestmentTrainingInput { MonthlyIncome = 9000, MonthlyExpenses = 5000, CurrentSavings = 2000, InvestmentRecommendation = "MutualFund" },
                new InvestmentTrainingInput { MonthlyIncome = 12000, MonthlyExpenses = 6000, CurrentSavings = 4000, InvestmentRecommendation = "StockMarket" },
                new InvestmentTrainingInput { MonthlyIncome = 4000, MonthlyExpenses = 3500, CurrentSavings = 300, InvestmentRecommendation = "EmergencyFund" },
                new InvestmentTrainingInput { MonthlyIncome = 7000, MonthlyExpenses = 4000, CurrentSavings = 1500, InvestmentRecommendation = "MutualFund" },
                new InvestmentTrainingInput { MonthlyIncome = 8000, MonthlyExpenses = 6000, CurrentSavings = 1000, InvestmentRecommendation = "FixedDeposit" },
                new InvestmentTrainingInput { MonthlyIncome = 10000, MonthlyExpenses = 4000, CurrentSavings = 3000, InvestmentRecommendation = "StockMarket" }
            };

            IDataView trainingData = mlContext.Data.LoadFromEnumerable(data);

            var pipeline = mlContext.Transforms.CopyColumns(outputColumnName: "Label", inputColumnName: "InvestmentRecommendation")
            .Append(mlContext.Transforms.Concatenate("Features",
                nameof(InvestmentTrainingInput.MonthlyIncome),
                nameof(InvestmentTrainingInput.MonthlyExpenses),
                nameof(InvestmentTrainingInput.CurrentSavings)))
            .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(labelColumnName: "Label", featureColumnName: "Features"))
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel")); // Convert key back to string after prediction


            var model = pipeline.Fit(trainingData);

            // Save the model
            mlContext.Model.Save(model, trainingData.Schema, outputPath);
            Console.WriteLine($"Model saved to: {outputPath}");
            */

            // Load data from txt file (CSV format) + added inputpath to parameters
            var data = mlContext.Data.LoadFromTextFile<InvestmentTrainingInput>(
                path: inputDataPath,
                hasHeader: true,
                separatorChar: ',');

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(InvestmentTrainingInput.InvestmentRecommendation))
                .Append(mlContext.Transforms.Concatenate("Features",
                    nameof(InvestmentTrainingInput.MonthlyIncome),
                    nameof(InvestmentTrainingInput.MonthlyExpenses),
                    nameof(InvestmentTrainingInput.CurrentSavings)))
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(data);

            mlContext.Model.Save(model, data.Schema, outputPath);

            Console.WriteLine($"Model trained and saved to: {outputPath}");
        }
    }
}

