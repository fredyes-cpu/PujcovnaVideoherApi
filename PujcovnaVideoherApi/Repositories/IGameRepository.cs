using PujcovnaVideoherApi.Entities;

namespace PujcovnaVideoherApi.Repositories
{
    public interface IGameRepository
    {
        Task<List<Game>> GetAllAsync();
        Task<Game?> GetByIdAsync(int id);
    }
}
