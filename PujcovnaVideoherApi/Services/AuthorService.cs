using PujcovnaVideoherApi.Entities;
using PujcovnaVideoherApi.Repositories;

namespace PujcovnaVideoherApi.Services
{
    public class AuthorService
    {

        private readonly IAuthorRepository _repository;

        public AuthorService(IAuthorRepository repository)
        {
            _repository = repository;

            Console.WriteLine("Vytvořen AuthorService");
            
        }

        public async Task<List<Author>> GetAllAsync()
        {
            return await _repository.GetAllAsync();

        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return await _repository.GetByIdAsync(id);
        }
    }


   
}
