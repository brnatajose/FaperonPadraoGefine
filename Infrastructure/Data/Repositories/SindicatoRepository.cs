using Core.Entities;
using Core.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories
{
    public class SindicatoRepository : ISindicatoRepository
    {
        private readonly ApplicationDbContext _context;

        public SindicatoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Sindicato?> ObterComEnderecoMunicipioAsync(Guid id)
        {
            return await _context.Sindicatos
                .Include(s => s.Endereco)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }

}