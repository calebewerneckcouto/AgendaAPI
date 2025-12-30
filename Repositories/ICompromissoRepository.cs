using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaAPI.Models;
using AgendaAPI.DTOs;

namespace AgendaAPI.Repositories
{
    public interface ICompromissoRepository
    {
        Task<IEnumerable<Compromisso>> GetAllAsync(PaginacaoDTO paginacao);
        Task<Compromisso?> GetByIdAsync(int id);  // Tornado nullable
        Task<Compromisso> CreateAsync(Compromisso compromisso);
        Task UpdateAsync(Compromisso compromisso);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}