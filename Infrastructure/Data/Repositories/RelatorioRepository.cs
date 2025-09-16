using Core.Entities;
using Core.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories
{
    public class RelatorioRepository : IRelatorioRepository
    {
        private readonly ApplicationDbContext _context;

        public RelatorioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Relatorio> GetByIdAsync(Guid id)
        {
            return await _context.Relatorios
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IReadOnlyList<Relatorio>> GetAllAsync()
        {
            return await _context.Relatorios
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Relatorio>> GetByUsuarioAsync(string usuario)
        {
            return await _context.Relatorios
                .Where(r => r.UsuarioCriacao == usuario)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Guid> AddAsync(Relatorio relatorio)
        {
            await _context.Relatorios.AddAsync(relatorio);
            await _context.SaveChangesAsync();
            return relatorio.Id;
        }

        public async Task<int> UpdateAsync(Relatorio relatorio)
        {
            _context.Relatorios.Update(relatorio);
            relatorio.DataAtualizacao = DateTime.UtcNow;
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var relatorio = await GetByIdAsync(id);
            if (relatorio == null) return 0;

            _context.Relatorios.Remove(relatorio);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Relatorios
                .AnyAsync(r => r.Id == id);
        }
    }
}