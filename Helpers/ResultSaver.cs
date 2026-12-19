using CsvHelper;
using System.Globalization;

namespace XBIOM
{
    /// <summary>
    /// Zajišťuje jednotné ukládání výsledků jednotlivých úloh do CSV souborů.
    /// </summary>
    public class ResultSaver
    {
        private const char CsvDelimiter = ';';

        /// <summary>
        /// Určuje pořadí sloupců pro CSV výstup diofantické rovnice.
        /// </summary>
        private static readonly string[] DiophantineHeaders =
        {
            "A",
            "B",
            "C",
            "D",
            "Result",
            "FitnessValue",
            "ChromosomeLength",
            "PopulationSize",
            "GenerationsTotal",
            "MutationProbability",
            "CrossoverProbability",
            "ElitismPercent",
            "CalculationTime",
            "CalculationSeconds",
            "RunStatus"
        };

        /// <summary>
        /// Určuje pořadí sloupců pro CSV výstup TSP řešeného genetickým algoritmem.
        /// </summary>
        private static readonly string[] SalesmanGAHeaders =
        {
            "RouteDistance",
            "FitnessValue",
            "DistanceMetric",
            "ClosedRoute",
            "ChromosomeLength",
            "PopulationSize",
            "GenerationsTotal",
            "MutationProbability",
            "CrossoverProbability",
            "ElitismPercent",
            "CalculationTime",
            "CalculationSeconds",
            "RunStatus"
        };

        /// <summary>
        /// Určuje pořadí sloupců pro CSV výstup symbolické regrese.
        /// </summary>
        private static readonly string[] SymbolicRegressionHeaders =
        {
            "Solution",
            "ErrorSumAbs",
            "MeanAbsoluteError",
            "ComplexityScore",
            "ChromosomeLength",
            "PopulationSize",
            "GenerationsTotal",
            "MutationProbability",
            "CrossoverProbability",
            "ElitismPercent",
            "ElitesCount",
            "CalculationTime",
            "CalculationSeconds",
            "RunStatus"
        };

        /// <summary>
        /// Určuje pořadí sloupců pro CSV výstup TSP řešeného SOM.
        /// </summary>
        private static readonly string[] SalesmanSOMHeaders =
        {
            "RouteDistance",
            "AverageError",
            "DistanceMetric",
            "ClosedRoute",
            "CitiesCount",
            "NeuronCount",
            "TrainingCycles",
            "InitialLearningRate",
            "FinalLearningRate",
            "CalculationTime",
            "CalculationSeconds",
            "RunStatus"
        };

        /// <summary>
        /// Zapíše jeden řádek výsledků do CSV a v případě potřeby vytvoří hlavičku souboru.
        /// </summary>
        private static void SaveResults<TResults>(string fileName, TResults results, string[] headers, Func<TResults, string[]> createRow)
            where TResults : Results
        {
            CsvWriterOptions options = CreateCsvWriterOptions();

            bool fileExists = PrepareCsvFile(fileName, headers, options);

            using (var writer = new StreamWriter(fileName, append: true))
            using (var csv = CsvWriter.Create(writer, options, leaveOpen: false))
            {
                if (!fileExists)
                {
                    WriteFields(csv, headers);
                }

                WriteFields(csv, createRow(results));
            }
        }

        /// <summary>
        /// Zkontroluje existující CSV hlavičku a při změně struktury odloží starý soubor do zálohy.
        /// </summary>
        private static bool PrepareCsvFile(string fileName, string[] headers, CsvWriterOptions options)
        {
            if (!File.Exists(fileName) || new FileInfo(fileName).Length == 0)
                return false;

            string? currentHeader = File.ReadLines(fileName).FirstOrDefault();
            string expectedHeader = CreateCsvHeader(headers, options);
            if (currentHeader == expectedHeader)
                return true;

            // Pokud se změnila struktura CSV, starý soubor ponecháme jako zálohu a nový založíme s aktuální hlavičkou.
            File.Move(fileName, CreateBackupFileName(fileName));
            return false;
        }

        /// <summary>
        /// Vytvoří nastavení CSV writeru používané napříč všemi exporty.
        /// </summary>
        private static CsvWriterOptions CreateCsvWriterOptions()
        {
            return CsvWriterOptions.Default with
            {
                Separator = CsvDelimiter,
                FormatProvider = CultureInfo.InvariantCulture
            };
        }

        /// <summary>
        /// Vytvoří očekávanou CSV hlavičku pro daný typ výsledků.
        /// </summary>
        private static string CreateCsvHeader(string[] headers, CsvWriterOptions options)
        {
            using var writer = new StringWriter(CultureInfo.InvariantCulture);
            using var csv = CsvWriter.Create(writer, options, leaveOpen: true);
            WriteFields(csv, headers);
            csv.Flush();
            return writer.ToString().TrimEnd('\r', '\n');
        }

        /// <summary>
        /// Zapíše jeden CSV řádek z již připravených textových hodnot.
        /// </summary>
        private static void WriteFields(CsvWriter csv, IEnumerable<string> values)
        {
            foreach (string value in values)
            {
                csv.WriteField(value);
            }

            csv.EndRecord();
        }

        /// <summary>
        /// Převede hodnotu na text uložený do CSV se stabilní invariantní kulturou.
        /// </summary>
        private static string FormatValue(string? value)
        {
            return value ?? "";
        }

        /// <summary>
        /// Převede hodnotu na text uložený do CSV se stabilní invariantní kulturou.
        /// </summary>
        private static string FormatValue(bool value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Převede hodnotu na text uložený do CSV se stabilní invariantní kulturou.
        /// </summary>
        private static string FormatValue(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Převede hodnotu na text uložený do CSV se stabilní invariantní kulturou.
        /// </summary>
        private static string FormatValue(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Sestaví CSV řádek výsledku diofantické rovnice.
        /// </summary>
        private static string[] CreateRow(DiophantineResults result)
        {
            return new[]
            {
                FormatValue(result.A),
                FormatValue(result.B),
                FormatValue(result.C),
                FormatValue(result.D),
                FormatValue(result.Result),
                FormatValue(result.FitnessValue),
                FormatValue(result.ChromosomeLength),
                FormatValue(result.PopulationSize),
                FormatValue(result.GenerationsTotal),
                FormatValue(result.MutationProbability),
                FormatValue(result.CrossoverProbability),
                FormatValue(result.ElitismPercent),
                FormatValue(result.CalculationTime),
                FormatValue(result.CalculationSeconds),
                FormatValue(result.RunStatus)
            };
        }

        /// <summary>
        /// Sestaví CSV řádek výsledku TSP řešeného genetickým algoritmem.
        /// </summary>
        private static string[] CreateRow(SalesmanGAResults result)
        {
            return new[]
            {
                FormatValue(result.RouteDistance),
                FormatValue(result.FitnessValue),
                FormatValue(result.DistanceMetric),
                FormatValue(result.ClosedRoute),
                FormatValue(result.ChromosomeLength),
                FormatValue(result.PopulationSize),
                FormatValue(result.GenerationsTotal),
                FormatValue(result.MutationProbability),
                FormatValue(result.CrossoverProbability),
                FormatValue(result.ElitismPercent),
                FormatValue(result.CalculationTime),
                FormatValue(result.CalculationSeconds),
                FormatValue(result.RunStatus)
            };
        }

        /// <summary>
        /// Sestaví CSV řádek výsledku symbolické regrese.
        /// </summary>
        private static string[] CreateRow(SymbolicRegressionResults result)
        {
            return new[]
            {
                FormatValue(result.Solution),
                FormatValue(result.FitnessValue),
                FormatValue(result.MeanAbsoluteError),
                FormatValue(result.ComplexityScore),
                FormatValue(result.ChromosomeLength),
                FormatValue(result.PopulationSize),
                FormatValue(result.GenerationsTotal),
                FormatValue(result.MutationProbability),
                FormatValue(result.CrossoverProbability),
                FormatValue(result.ElitismPercent),
                FormatValue(result.ElitesCount),
                FormatValue(result.CalculationTime),
                FormatValue(result.CalculationSeconds),
                FormatValue(result.RunStatus)
            };
        }

        /// <summary>
        /// Sestaví CSV řádek výsledku TSP řešeného SOM.
        /// </summary>
        private static string[] CreateRow(SalesmanSOMResults result)
        {
            return new[]
            {
                FormatValue(result.RouteDistance),
                FormatValue(result.AverageError),
                FormatValue(result.DistanceMetric),
                FormatValue(result.ClosedRoute),
                FormatValue(result.CitiesCount),
                FormatValue(result.NeuronCount),
                FormatValue(result.TrainingCycles),
                FormatValue(result.InitialLearningRate),
                FormatValue(result.FinalLearningRate),
                FormatValue(result.CalculationTime),
                FormatValue(result.CalculationSeconds),
                FormatValue(result.RunStatus)
            };
        }

        /// <summary>
        /// Sestaví unikátní název záložního CSV souboru se starší strukturou.
        /// </summary>
        private static string CreateBackupFileName(string fileName)
        {
            string directory = Path.GetDirectoryName(fileName) ?? "";
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            string backupFileName = Path.Combine(directory, $"{fileNameWithoutExtension}_old_{timestamp}{extension}");
            int counter = 1;

            while (File.Exists(backupFileName))
            {
                backupFileName = Path.Combine(directory, $"{fileNameWithoutExtension}_old_{timestamp}_{counter}{extension}");
                counter++;
            }

            return backupFileName;
        }

        /// <summary>
        /// Uloží výsledek diofantické rovnice do CSV.
        /// </summary>
        public static void SaveResultToCSV(string fileName, DiophantineResults results)
        {
            SaveResults(fileName, results, DiophantineHeaders, CreateRow);
        }

        /// <summary>
        /// Uloží výsledek TSP řešeného genetickým algoritmem do CSV.
        /// </summary>
        public static void SaveResultToCSV(string fileName, SalesmanGAResults results)
        {
            SaveResults(fileName, results, SalesmanGAHeaders, CreateRow);
        }

        /// <summary>
        /// Uloží výsledek symbolické regrese do CSV.
        /// </summary>
        public static void SaveResultToCSV(string fileName, SymbolicRegressionResults results)
        {
            SaveResults(fileName, results, SymbolicRegressionHeaders, CreateRow);
        }

        /// <summary>
        /// Uloží výsledek TSP řešeného SOM do CSV.
        /// </summary>
        public static void SaveResultToCSV(string fileName, SalesmanSOMResults results)
        {
            SaveResults(fileName, results, SalesmanSOMHeaders, CreateRow);
        }
    }

    /// <summary>
    /// Společné hodnoty, které se ukládají u více typů výpočetních úloh.
    /// </summary>
    public class Results
    {
        public double FitnessValue { get; set; }
        public string? CalculationTime { get; set; }
        public double CalculationSeconds { get; set; }
        public string? RunStatus { get; set; }
        public int ChromosomeLength {  get; set; }
        public int GenerationsTotal { get; set; }
        public double MutationProbability { get; set; }
    }

    /// <summary>
    /// Výsledek jednoho běhu genetického algoritmu pro diofantickou rovnici.
    /// </summary>
    public class DiophantineResults : Results
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }
        public int D { get; set; }
        public double Result { get; set; }

        public int PopulationSize { get; set; }
        public int ElitismPercent { get; set; }
        public double CrossoverProbability { get; set; }
    }

    /// <summary>
    /// Výsledek jednoho běhu genetického algoritmu pro úlohu obchodního cestujícího.
    /// </summary>
    public class SalesmanGAResults : Results
    {
        public string? Solution { get; set; } //trasa
        public double RouteDistance { get; set; }
        public string? DistanceMetric { get; set; }
        public bool ClosedRoute { get; set; }
        public int PopulationSize { get; set; }
        public int ElitismPercent { get; set; }
        public double CrossoverProbability { get; set; }
    }

    /// <summary>
    /// Výsledek jednoho běhu SOM varianty úlohy obchodního cestujícího.
    /// </summary>
    public class SalesmanSOMResults : Results
    {
        public string? Solution { get; set; } //trasa
        public double RouteDistance { get; set; }
        public int CitiesCount { get; set; }
        public int NeuronCount { get; set; }
        public int TrainingCycles { get; set; }
        public double InitialLearningRate { get; set; }
        public double FinalLearningRate { get; set; }
        public double AverageError { get; set; }
        public string? DistanceMetric { get; set; }
        public bool ClosedRoute { get; set; }
    }

    /// <summary>
    /// Výsledek jednoho běhu symbolické regrese včetně chyby a složitosti rovnice.
    /// </summary>
    public class SymbolicRegressionResults : Results
    {
        public string? Solution { get; set; } //předpis funkce
        public double MeanAbsoluteError { get; set; }
        public int ComplexityScore { get; set; }
        public int PopulationSize { get; set; }
        public double CrossoverProbability { get; set; }
        public double ElitismPercent { get; set; }
        public int ElitesCount { get; set; }
    }
}
