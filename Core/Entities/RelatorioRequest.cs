namespace Core.Entities

{
    public class RelatorioRequest
{
    public string NomeRelatorio { get; set; }
    public Dictionary<string, string> Filtros { get; set; } = new();
}}