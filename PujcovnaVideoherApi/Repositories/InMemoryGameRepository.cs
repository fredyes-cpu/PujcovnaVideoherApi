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

        public InMemoryGameRepository()
        {
            Console.WriteLine("Vytvořen InMemoryGameRepository");
        }
    }
}
