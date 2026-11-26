using PujcovnaVideoherApi.Entities;

namespace PujcovnaVideoherApi.Repositories
{
    public interface IAuthorRepository
    {
        Task<List<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
    }
}
