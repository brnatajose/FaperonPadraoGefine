using System.Text;

public static class CsvHelper
{
    public static string GenerateCsv<T>(IEnumerable<T> items, string[] headers, Func<T, string[]> rowGenerator)
    {
        var csv = new StringBuilder();

        // Cabeçalho
        csv.AppendLine(string.Join(",", headers.Select(EscapeCsvValue)));

        // Linhas
        foreach (var item in items)
        {
            var rowValues = rowGenerator(item);
            csv.AppendLine(string.Join(",", rowValues.Select(EscapeCsvValue)));
        }

        return csv.ToString();
    }

    private static string EscapeCsvValue(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;

        // Se contiver vírgulas, aspas ou quebras de linha, coloca entre aspas
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}