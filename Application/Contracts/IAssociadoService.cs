using Application.DTOs.Auth;

namespace Application.Contracts.Auth
{

    public interface IAssociadoService
    {
        Task<string> GerarNumeroFiliacaoAsync(Guid sindicatoId);
    }
}