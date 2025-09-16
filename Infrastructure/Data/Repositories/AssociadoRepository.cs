using Core.Entities;
using Core.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories
{
    public class AssociadoRepository : IAssociadoRepository
    {
        private readonly ApplicationDbContext _context;

        public AssociadoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Associado>> ListarTodosAsync()
        {
            return await _context.Associados.AsNoTracking().ToListAsync();
        }

        public async Task<int> ContarPorSindicatoAsync(Guid sindicatoId)
        {
            return await _context.Associados
                .Where(a => a.SindicatoId == sindicatoId)
                .CountAsync();
        }
    }
}