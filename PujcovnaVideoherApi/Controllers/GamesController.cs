using Microsoft.AspNetCore.Mvc;
using PujcovnaVideoherApi.Entities;
using PujcovnaVideoherApi.Services;

namespace PujcovnaVideoherApi.Controllers
{
    [ApiController]
    [Route("api/games")]
    public class GamesController : ControllerBase
    {
        private readonly GameService _service;

        public GamesController(GameService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Game>>> GetAll()
        {
            List<Game> games = await _service.GetAllAsync();
            return Ok(games);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Game>> GetById(int id)
        {
            Game? game = await _service.GetByIdAsync(id);

            if (game is not null)
            {
                return Ok(game);
            }

            return NotFound();
        }
    }
}
