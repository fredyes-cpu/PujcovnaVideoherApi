using Microsoft.AspNetCore.Mvc;
using PujcovnaVideoherApi.Dtos;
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

        [HttpPost]
        public async Task<ActionResult<Game>> Create(CreateGameDto dto)
        {
            try
            {
                Game created = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Game>> Update(int id, UpdateGameDto dto)
        {
            try
            {
                Game? updated = await _service.UpdateAsync(id, dto);

                if (updated is null)
                {
                    return NotFound();
                }

                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
