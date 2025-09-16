using Core.Entities;

namespace Core.Interfaces
{
    public interface ITransacaoRepository
    {
        Task<IEnumerable<Transacao>> ListarTodosAsync();
    }
}
