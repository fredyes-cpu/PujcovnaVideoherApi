using Microsoft.AspNetCore.Mvc;
using PujcovnaVideoherApi.Entities;
using PujcovnaVideoherApi.Services;

namespace PujcovnaVideoherApi.Controllers
{

    [ApiController]
    [Route("api/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly AuthorService _service;

        public AuthorsController(AuthorService service)
        {
            _service = service;
        }
       

        [HttpGet]

        public async Task<ActionResult<List<Author>>> GetAll()
        {
            List<Author> authors = await _service.GetAllAsync();
            return Ok(authors);
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<Author>> GetById(int id)
        {// logika dop servisu
            Author? author = await _service.GetByIdAsync(id);

            if (author is not null)
            {
                return Ok(author);
            }

            return NotFound();
        }
    }
}
