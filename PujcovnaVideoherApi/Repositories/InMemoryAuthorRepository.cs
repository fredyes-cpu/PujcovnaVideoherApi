using PujcovnaVideoherApi.Entities;
using System.Net.WebSockets;

namespace PujcovnaVideoherApi.Repositories
{

    public class InMemoryAuthorRepository : IAuthorRepository
    {
        private readonly List<Author> _authors = new List<Author>
        {
            new Author {Id = 1, FirstName = "Karel", LastName = "Čapek", BirthYear = 1898},
            new Author {Id = 2, FirstName = "Božena", LastName = "Němcová", BirthYear = 1828}
        }; 

        public Task<List<Author>> GetAllAsync()
        {
            return Task.FromResult(_authors.ToList());
        }

        public Task<Author?> GetByIdAsync(int id)
        {
            foreach (var a in _authors)
            {
                if (a.Id == id)
                {
                    return Task.FromResult(a);
                }
            }
            return null;
        }

        public InMemoryAuthorRepository()
        {
            Console.WriteLine("Vytvořen InMemoryAuthorRepository");
        }
    }
}

