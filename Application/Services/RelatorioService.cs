using Application.Contracts.Auth;
using ClosedXML.Excel;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Text.Json;

namespace Core.Services
{
    public class RelatorioService : IRelatorioService
    {
        private readonly IRelatorioRepository _relatorioRepository;
        private readonly IAssociadoRepository _associadoRepository;
        private readonly ITransacaoRepository _transacaoRepository;

        public RelatorioService(IRelatorioRepository relatorioRepository, IAssociadoRepository associadoRepository, ITransacaoRepository transacaoRepository)
        {
            _relatorioRepository = relatorioRepository;
            _associadoRepository = associadoRepository;
            _transacaoRepository = transacaoRepository;
        }

        public async Task<IEnumerable<Relatorio>> ListarTodosAsync()
        {
            return await _relatorioRepository.GetAllAsync();
        }

        public async Task<Relatorio> ObterPorIdAsync(Guid id)
        {
            return await _relatorioRepository.GetByIdAsync(id);
        }

        public async Task<Guid> CriarAsync(Relatorio relatorio)
        {
            relatorio.DataCriacao = DateTime.UtcNow;
            return await _relatorioRepository.AddAsync(relatorio);
        }

        public async Task<bool> AtualizarAsync(Relatorio relatorio)
        {
            relatorio.DataAtualizacao = DateTime.UtcNow;
            var result = await _relatorioRepository.UpdateAsync(relatorio);
            return result > 0;
        }

        public async Task<bool> ExcluirAsync(Guid id)
        {
            var result = await _relatorioRepository.DeleteAsync(id);
            return result > 0;
        }

        public async Task<byte[]> GerarRelatorioUsuarios()
        {
            var associados = await _associadoRepository.ListarTodosAsync();
            var transacoes = await _transacaoRepository.ListarTodosAsync();

            using var workbook = new XLWorkbook();

            CriarAbaAssociados(workbook, associados);
            CriarAbaAdimplentes(workbook, associados);
            CriarAbaAniversariantes(workbook, associados);
            CriarAbaTransacoes(workbook, transacoes);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private void CriarAbaAssociados(XLWorkbook workbook, IEnumerable<Associado> associados)
        {
            var ws = workbook.Worksheets.Add("Associados");
            ws.Cell(1, 1).Value = "Nome Completo";
            ws.Cell(1, 2).Value = "CPF";
            ws.Cell(1, 3).Value = "Número Afiliação";
            ws.Cell(1, 4).Value = "Status";

            int row = 2;
            foreach (var associado in associados)
            {
                ws.Cell(row, 1).Value = associado.Nome;
                ws.Cell(row, 2).Value = associado.Cpf;
                ws.Cell(row, 3).Value = associado.NumeroFiliacao;
                ws.Cell(row, 4).Value = associado.Status.ToString();
                row++;
            }

            FormatarCabecalho(ws);
        }

        private void CriarAbaAdimplentes(XLWorkbook workbook, IEnumerable<Associado> associados)
        {
            var ws = workbook.Worksheets.Add("Adimplentes e Inadimplentes");
            ws.Cell(1, 1).Value = "Nome";
            ws.Cell(1, 2).Value = "Data de Filiação";
            ws.Cell(1, 3).Value = "Status";

            int row = 2;
            foreach (var associado in associados)
            {
                ws.Cell(row, 1).Value = associado.Nome;
                ws.Cell(row, 2).Value = associado.DataFiliação;
                ws.Cell(row, 3).Value = associado.Status.ToString();
                row++;
            }

            FormatarCabecalho(ws);
        }

        private void CriarAbaAniversariantes(XLWorkbook workbook, IEnumerable<Associado> associados)
        {
            var ws = workbook.Worksheets.Add("Aniversariantes");
            ws.Cell(1, 1).Value = "Nome";
            ws.Cell(1, 2).Value = "Data de Nascimento";
            ws.Cell(1, 3).Value = "Email";

            int row = 2;
            foreach (var associado in associados)
            {
                ws.Cell(row, 1).Value = associado.Nome;
                ws.Cell(row, 2).Value = associado.DataNascimento;
                ws.Cell(row, 3).Value = associado.Email;
                row++;
            }

            FormatarCabecalho(ws);
        }

        private void CriarAbaTransacoes(XLWorkbook workbook, IEnumerable<Transacao> transacoes)
        {
            var ws = workbook.Worksheets.Add("Entradas e Saídas");
            ws.Cell(1, 1).Value = "Descrição";
            ws.Cell(1, 2).Value = "Data de Pagamento";
            ws.Cell(1, 3).Value = "Valor de Pagamento";
            ws.Cell(1, 4).Value = "Forma de Pagamento";

            int row = 2;
            foreach (var transacao in transacoes)
            {
                ws.Cell(row, 1).Value = transacao.Descricao;
                ws.Cell(row, 2).Value = transacao.DataPagamento;
                ws.Cell(row, 3).Value = transacao.Valor;
                ws.Cell(row, 3).Style.NumberFormat.Format = "R$ #,##0.00";
                ws.Cell(row, 4).Value = transacao.FormaPagamento.ToString();
                row++;
            }

            FormatarCabecalho(ws);
        }

        private static void FormatarCabecalho(IXLWorksheet ws)
        {
            var headerRange = ws.Range(1, 1, 1, ws.LastColumnUsed().ColumnNumber());
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#00695c");
            headerRange.SetAutoFilter();
            ws.Columns().AdjustToContents();
        }


        public async Task<byte[]> GerarRelatorioAsync(Guid id)
        {
            var relatorio = await _relatorioRepository.GetByIdAsync(id);
            if (relatorio == null) return null;

            switch (relatorio.Formato)
            {
                case FormatoRelatorio.Excel:
                    return GerarExcel(relatorio);
                case FormatoRelatorio.Pdf:
                    return GerarPdf(relatorio);
                case FormatoRelatorio.Csv:
                    return GerarCsv(relatorio);
                case FormatoRelatorio.Json:
                default:
                    return JsonSerializer.SerializeToUtf8Bytes(relatorio);
            }
        }


        private byte[] GerarExcel(Relatorio relatorio)
        {
            // Implementação com EPPlus ou ClosedXML
            throw new NotImplementedException();
        }

        private byte[] GerarPdf(Relatorio relatorio)
        {
            // Implementação com DinkToPdf ou iTextSharp
            throw new NotImplementedException();
        }

        private byte[] GerarCsv(Relatorio relatorio)
        {
            // Implementação de geração de CSV
            throw new NotImplementedException();
        }
    }
}