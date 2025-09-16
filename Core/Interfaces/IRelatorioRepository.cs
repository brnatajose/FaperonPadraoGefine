using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IRelatorioRepository
    {
        Task<Relatorio> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Relatorio>> GetAllAsync();
        Task<IReadOnlyList<Relatorio>> GetByUsuarioAsync(string usuario);
        Task<Guid> AddAsync(Relatorio relatorio);
        Task<int> UpdateAsync(Relatorio relatorio);
        Task<int> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}
