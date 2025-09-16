using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface ISindicatoRepository
    {
        Task<Sindicato?> ObterComEnderecoMunicipioAsync(Guid id);
    }
}
