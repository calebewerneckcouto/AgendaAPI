using Microsoft.EntityFrameworkCore;
using AgendaAPI.Data;
using AgendaAPI.Models;
using AgendaAPI.DTOs;

namespace AgendaAPI.Repositories
{
    public class CompromissoRepository : ICompromissoRepository
    {
        private readonly AgendaContext _context;

        public CompromissoRepository(AgendaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Compromisso>> GetAllAsync(PaginacaoDTO paginacao)
        {
            return await _context.Compromissos
                .OrderBy(c => c.DataHora)
                .Skip((paginacao.Pagina - 1) * paginacao.ItensPorPagina)
                .Take(paginacao.ItensPorPagina)
                .ToListAsync();
        }

        public async Task<Compromisso?> GetByIdAsync(int id)
        {
            return await _context.Compromissos.FindAsync(id);
        }

        public async Task<Compromisso> CreateAsync(Compromisso compromisso)
        {
            _context.Compromissos.Add(compromisso);
            await _context.SaveChangesAsync();
            return compromisso;
        }

        public async Task UpdateAsync(Compromisso compromisso)
        {
            compromisso.DataAtualizacao = DateTime.Now;
            _context.Entry(compromisso).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var compromisso = await GetByIdAsync(id);
            if (compromisso != null)
            {
                _context.Compromissos.Remove(compromisso);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Compromissos.AnyAsync(c => c.Id == id);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Compromissos.CountAsync();
        }
    }
}