using Application.Contracts.Auth;
using Core.Interfaces.Repositories;
using Core.Helpers;

namespace Application.Services
{
    public class AssociadoService : IAssociadoService
    {
        private readonly ISindicatoRepository _sindicatoRepo;
        private readonly IAssociadoRepository _associadoRepo;

        public AssociadoService(
            ISindicatoRepository sindicatoRepo,
            IAssociadoRepository associadoRepo)
        {
            _sindicatoRepo = sindicatoRepo;
            _associadoRepo = associadoRepo;
        }

        public async Task<string> GerarNumeroFiliacaoAsync(Guid sindicatoId)
        {
            var sindicato = await _sindicatoRepo.ObterComEnderecoMunicipioAsync(sindicatoId);

            if (sindicato == null)
                throw new Exception("Sindicato não encontrado.");

            var siglaMunicipio = MunicipioHelper.ObterSigla(sindicato.Endereco?.Cidade) ?? "XX";
            var totalAssociados = await _associadoRepo.ContarPorSindicatoAsync(sindicatoId);
            var numeroSequencial = (totalAssociados + 1).ToString("D5");

            var numero = $"SR{siglaMunicipio}{numeroSequencial}";

            if (!string.IsNullOrWhiteSpace(sindicato.ExtensaoBase))
                numero += $"-{sindicato.ExtensaoBase.ToUpper()}";

            return numero;
        }
    }
}