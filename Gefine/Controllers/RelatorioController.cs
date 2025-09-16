using Application.Contracts.Auth;
using Core.Entities;
using FastReport.Export.PdfSimple;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class RelatorioController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnv;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RelatorioController> _logger;
        private readonly IRelatorioService _relatorioService;

        public RelatorioController(ApplicationDbContext context, IWebHostEnvironment webHostEnv, ILogger<RelatorioController> logger, IRelatorioService relatorioService)
        {
            _context = context;
            _webHostEnv = webHostEnv;
            _logger = logger;
            _relatorioService = relatorioService;
        }

        // GET: /Relatorio
        public IActionResult Index()
        {
            var relatorios = new List<RelatorioInfo>
            {
                new() {
                    Nome = "Usuários Ativos",
                    Descricao = "Lista de todos os usuários ativos no sistema",
                    Endpoint = "usuarios-ativos"
                },
                new() {
                    Nome = "Transações Recentes",
                    Descricao = "Transações realizadas nos últimos 30 dias",
                    Endpoint = "transacoes-recentes"
                },
                // Adicione novos relatórios aqui
            };

            return View(relatorios);
        }
        //Relatório de filiados; relatório de aniversariantes, relatório de adimplentes e inadimplentes, entradas e saídas, relatório de mensalidades, relatório geral de entradas e saídas para prestação de contas, relatório financeiro bancário e outros


        [Route("CreateReport")]
        public async Task<IActionResult> CreateReport()

        {
            var caminhoReport = Path.Combine(_webHostEnv.WebRootPath, @"reports\transacoes.frx");

            var reportFile = caminhoReport;

            var freport = new FastReport.Report();


            var transacoes = await _context.Transacoes.ToListAsync();

            freport.Dictionary.RegisterBusinessObject(transacoes, "transacoes", 1, true);

            freport.Report.Save(reportFile);

            return Ok($" Relatorio gerado: {caminhoReport}");

        }

        public async Task<IActionResult> Csv()
        {
            var content = await _relatorioService.GerarRelatorioUsuarios();
            return File(content, "aplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Relatorio.xlsx");
        }

        public async Task<IActionResult> Pdf()
        {
            var freport = new FastReport.Report();
            freport.Report.Load(Path.Combine(_webHostEnv.WebRootPath, @"reports\GEFINE.frx"));

            await freport.PrepareAsync();
            var pdfExport = new PDFSimpleExport();

            using MemoryStream ms = new MemoryStream();
            pdfExport.Export(freport, ms);
            await ms.FlushAsync();
            return File(ms.ToArray(), "application/pdf");
        }
        // POST: /Relatorio/Gerar
        [HttpPost]
        public async Task<IActionResult> Gerar(string nomeRelatorio, Dictionary<string, string> filtros)
        {
            try
            {
                var csvContent = nomeRelatorio switch
                {
                    "usuarios-ativos" => await GerarRelatorioUsuariosAtivos(filtros),
                    "transacoes-recentes" => await GerarRelatorioTransacoesRecentes(filtros),
                    _ => throw new ArgumentException($"Relatório '{nomeRelatorio}' não encontrado")
                };

                var fileName = $"{nomeRelatorio}-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
                return File(Encoding.UTF8.GetBytes(csvContent), "text/csv", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar relatório");
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }


        private async Task<string> GerarRelatorioUsuariosAtivos(Dictionary<string, string> filtros)
        {
            var query = _context.Users
                .Include(u => u.Sindicato)
                .AsQueryable();

            // Aplicar filtros se existirem
            if (filtros != null && filtros.TryGetValue("sindicatoId", out var sindicatoId))
            {
                if (sindicatoId is not null)
                {
                    query = query.Where(u => u.SindicatoId == Guid.Parse(sindicatoId));
                }
            }

            var usuarios = await query.ToListAsync();

            return CsvHelper.GenerateCsv(
                usuarios,
                new[] { "Nome Completo", "Email", "Sindicato" },
                u => new[]
                {
                    u.NomeCompleto,
                    u.Email,
                    u.Sindicato?.Nome ?? "N/A",
                });
        }

        private async Task<string> GerarRelatorioTransacoesRecentes(Dictionary<string, string> filtros)
        {
            var dataInicio = DateTime.Now.AddDays(-30);
            if (filtros != null && filtros.TryGetValue("dataInicio", out var dataInicioStr))
            {
                dataInicio = DateTime.Parse(dataInicioStr);
            }

            var query = _context.Transacoes
                .Where(t => t.DataPagamento >= dataInicio)
                .Include(t => t.ContaBancaria)
                .ThenInclude(c => c.Sindicato)
                .OrderByDescending(t => t.DataPagamento);

            var transacoes = await query.ToListAsync();

            return CsvHelper.GenerateCsv(
                transacoes,
                new[] { "Data", "Valor", "tipo Transação", "Descrição", "Conta Bancária", "Sindicato" },
                t => new[]
                {
                    t.DataPagamento?.ToString("yyyy-MM-dd HH:mm:ss"),
                    t.Valor.ToString("N2"),t.Tipo.ToString(),
                    t.Descricao,
                    t.ContaBancaria?.NumeroConta ?? "N/A",
                    t.ContaBancaria?.Sindicato?.Nome ?? "N/A"
                });
        }
    }

    public class RelatorioInfo
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string Endpoint { get; set; }
    }

    public static class CsvHelper
    {
        public static string GenerateCsv<T>(IEnumerable<T> items, string[] headers, Func<T, string[]> rowGenerator)
        {
            var csv = new StringBuilder();

            // Cabeçalho
            csv.AppendLine(string.Join(";", headers.Select(EscapeCsvValue)));

            // Linhas
            foreach (var item in items)
            {
                var rowValues = rowGenerator(item);
                csv.AppendLine(string.Join(";", rowValues.Select(EscapeCsvValue)));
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
}