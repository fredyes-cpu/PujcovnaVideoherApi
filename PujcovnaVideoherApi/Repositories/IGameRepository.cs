using PujcovnaVideoherApi.Entities;

namespace PujcovnaVideoherApi.Repositories
{
    public interface IGameRepository
    {
        Task<List<Game>> GetAllAsync();
        Task<Game?> GetByIdAsync(int id);
        Task<Game> AddAsync(Game game);
        Task<bool> DeleteAsync(int id);
        Task<Game?> UpdateAsync(int id, Game game);
    }
}
