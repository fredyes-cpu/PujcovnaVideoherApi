using PujcovnaVideoherApi.Entities;
using PujcovnaVideoherApi.Repositories;

namespace PujcovnaVideoherApi.Services
{
    public class GameService
    {
        private readonly IGameRepository _repository;

        public GameService(IGameRepository repository)
        {
            _repository = repository;
            Console.WriteLine("Vytvořen GameService");
        }

        public async Task<List<Game>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return await _repository.GetByIdAsync(id);
        }
    }
}
