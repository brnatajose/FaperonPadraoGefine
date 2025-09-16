using Core.Entities;

namespace Core.Interfaces.Identity
{
    public interface ICustomPasswordValidator
    {
        Task<Associado> GetByIdAsync(Guid id);
        Task<IEnumerable<Associado>> GetAllAsync();
        Task AddAsync(Associado associado);
        Task UpdateAsync(Associado associado);
        Task DeleteAsync(Guid id);
    }

}
