/*
using MLAnalyticsApp;
//Load sample data
var sampleData = new AnalyticsModel.ModelInput()
{
    Col0 = 90000F,
};

//Load model and predict output
var result = AnalyticsModel.Predict(sampleData);

// If Prediction is 1, sentiment is "Positive"; otherwise, sentiment is "Negative"
var text = result.PredictedLabel == 1 ? "Positive" : "Negative";
Console.WriteLine($"Text: {sampleData.Col0}\nIncome: {text}");
*/

/*
 * using dump data
using MLAnalyticsApp;

class Program
{
    static void Main(string[] args)
    {
        string modelPath = Path.Combine(Environment.CurrentDirectory, "InvestmentModel.zip");
        InvestmentModelTrainer.TrainAndSaveModel(modelPath);
    }
}
*/

using Microsoft.ML;
using MLAnalyticsApp;
using MLAnalyticsApp.TransactionAdviceAnalytics;

class Program
{
    static void Main(string[] args)
    {
        string dataPath = Path.Combine(AppContext.BaseDirectory, "training_transaction_classification.txt");
        string modelPath = Path.Combine(AppContext.BaseDirectory, "MLModels", "TransactionCategorization.zip");

        // Ensure the directory exists
        var modelDir = Path.GetDirectoryName(modelPath);
        if (!Directory.Exists(modelDir))
        {
            Directory.CreateDirectory(modelDir!);
        }


        TransactionCategorizer categorizer = new TransactionCategorizer();
        categorizer.Train(dataPath);

        

        string input;
        do
        {
            Console.WriteLine();
            Console.WriteLine("Pick input:");
            input = Console.ReadLine();

            var result = categorizer.PredictCategory(input);

            Console.WriteLine($"Result: {result}");
        }
        while (!string.IsNullOrWhiteSpace(input) && input.ToLowerInvariant() != "q");
    }
}






