using PujcovnaVideoherApi.Dtos;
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

        public async Task<Game> CreateAsync(CreateGameDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException("Název hry nesmí být prázdný.");
            }

            List<Game> allGames = await _repository.GetAllAsync();

            foreach (Game game in allGames)
            {
                if (game.Title.Equals(dto.Title.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Hra s tímto názvem již existuje.");
                }
            }

            Game gameToCreate = new Game
            {
                Title = dto.Title.Trim(),
                MinAge = dto.MinAge,
                TotalCopies = dto.TotalCopies,
                CategoryId = dto.CategoryId
            };

            return await _repository.AddAsync(gameToCreate);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return await _repository.DeleteAsync(id);
        }

        public async Task<Game?> UpdateAsync(int id, UpdateGameDto dto)
        {
            if (id <= 0)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException("Název hry nesmí být prázdný.");
            }

            List<Game> allGames = await _repository.GetAllAsync();

            foreach (Game game in allGames)
            {
                if (game.Id != id &&
                    game.Title.Equals(dto.Title.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Hra s tímto názvem již existuje.");
                }
            }

            Game gameToUpdate = new Game
            {
                Title = dto.Title.Trim(),
                MinAge = dto.MinAge,
                TotalCopies = dto.TotalCopies,
                CategoryId = dto.CategoryId
            };

            return await _repository.UpdateAsync(id, gameToUpdate);
        }
    }
}
