using PujcovnaVideoherApi.Entities;

namespace PujcovnaVideoherApi.Repositories
{
    public class InMemoryGameRepository : IGameRepository
    {
        private readonly List<Game> _games = new()
        {
            new Game { Id = 10, Title = "Cyberpunk 2077", MinAge = 18, TotalCopies = 3, CategoryId = 2 },
            new Game { Id = 11, Title = "The Witcher 3: Wild Hunt", MinAge = 18, TotalCopies = 5, CategoryId = 2 },
            new Game { Id = 12, Title = "Minecraft", MinAge = 7, TotalCopies = 4, CategoryId = 1 }
        };

        public Task<List<Game>> GetAllAsync()
        {
            return Task.FromResult(_games.ToList());
        }

        public Task<Game?> GetByIdAsync(int id)
        {
            Game? game = _games.FirstOrDefault(g => g.Id == id);
            return Task.FromResult(game);
        }

        public Task<Game> AddAsync(Game game)
        {
            int maxId = 0;

            foreach (Game g in _games)
            {
                if (g.Id > maxId)
                {
                    maxId = g.Id;
                }
            }

            game.Id = maxId + 1;
            _games.Add(game);

            return Task.FromResult(game);
        }

        public Task<bool> DeleteAsync(int id)
        {
            Game? found = _games.FirstOrDefault(g => g.Id == id);

            if (found is null)
            {
                return Task.FromResult(false);
            }

            _games.Remove(found);
            return Task.FromResult(true);
        }

        public Task<Game?> UpdateAsync(int id, Game game)
        {
            Game? existing = _games.FirstOrDefault(g => g.Id == id);

            if (existing is null)
            {
                return Task.FromResult<Game?>(null);
            }

            existing.Title = game.Title;
            existing.MinAge = game.MinAge;
            existing.TotalCopies = game.TotalCopies;
            existing.CategoryId = game.CategoryId;

            return Task.FromResult<Game?>(existing);
        }

        public InMemoryGameRepository()
        {
            Console.WriteLine("Vytvořen InMemoryGameRepository");
        }
    }
}
