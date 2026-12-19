namespace XBIOM.Tests;

public class ResultSaverTests
{
    [Fact]
    public void SaveResultToCSV_WritesSymbolicRegressionHeaderAndRow()
    {
        string fileName = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.csv");

        try
        {
            SymbolicRegressionResults results = new()
            {
                Solution = "x+1",
                FitnessValue = 1.25,
                MeanAbsoluteError = 0.5,
                ComplexityScore = 3,
                ChromosomeLength = 10,
                PopulationSize = 100,
                GenerationsTotal = 50,
                MutationProbability = 0.05,
                CrossoverProbability = 0.8,
                ElitismPercent = 10,
                ElitesCount = 10,
                CalculationTime = "00:00:01",
                CalculationSeconds = 1.2,
                RunStatus = "OK"
            };

            ResultSaver.SaveResultToCSV(fileName, results);

            string[] lines = File.ReadAllLines(fileName);

            Assert.Equal(
                "Solution;ErrorSumAbs;MeanAbsoluteError;ComplexityScore;ChromosomeLength;PopulationSize;GenerationsTotal;MutationProbability;CrossoverProbability;ElitismPercent;ElitesCount;CalculationTime;CalculationSeconds;RunStatus",
                lines[0]);
            Assert.Equal("x+1;1.25;0.5;3;10;100;50;0.05;0.8;10;10;00:00:01;1.2;OK", lines[1]);
        }
        finally
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
        }
    }
}
