using Application.DTOs.Auth;
using Core.Entities;

namespace Application.Contracts.Auth
{
    public interface IRelatorioService
    {
        Task<byte[]> GerarRelatorioUsuarios();
        Task<IEnumerable<Relatorio>> ListarTodosAsync();
        Task<Relatorio> ObterPorIdAsync(Guid id);
        Task<Guid> CriarAsync(Relatorio relatorio);
        Task<bool> AtualizarAsync(Relatorio relatorio);
        Task<bool> ExcluirAsync(Guid id);
        Task<byte[]> GerarRelatorioAsync(Guid id);
    }
}