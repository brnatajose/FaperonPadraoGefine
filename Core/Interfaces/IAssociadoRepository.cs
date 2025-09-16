using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IAssociadoRepository
    {
        Task<IEnumerable<Associado>> ListarTodosAsync();
        Task<int> ContarPorSindicatoAsync(Guid sindicatoId);
    }
}
