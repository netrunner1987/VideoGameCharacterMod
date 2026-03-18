using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoGameCharacter.Application.Dtos;
using VideoGameCharacter.Application.Interfaces;
using VideoGameCharacter.Domain.Entities;
using VideoGameCharacter.Infrastructure.Repositories;

namespace VideoGameCharacterApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharacterSPController : ControllerBase
    {
        private readonly CharacterSPRepository _repo;

        public CharacterSPController(CharacterSPRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repo.GetAllCharacters());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var character = _repo.GetAllCharacters().FirstOrDefault(c => c.Id == id);
            return character is null ? NotFound("Character with the given Id was not found.") : Ok(character);
        }

        [HttpPost]
        public IActionResult Insert(Character character)
        {
            _repo.InsertCharacter(character);
            return CreatedAtAction(nameof(Get), new { id = character.Id }, character);
        }

        [HttpPut]
        public IActionResult Update(Character character)
        {
            _repo.UpdateCharacter(character);
            return Ok("Updated character with Id: " + character.Id);

            //var existingCharacter = _repo.GetAllCharacters().FirstOrDefault(c => c.Id == id);
            //if (existingCharacter is null)
            //    return NotFound("Character with the given Id was not found.");
            //_repo.UpdateCharacter(id, character);
            //return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var character = _repo.GetAllCharacters().FirstOrDefault(c => c.Id == id);
            if (character is null)
                return NotFound("Character with the given Id was not found.");
            _repo.DeleteCharacter(id);
            return NoContent();
        }
    }
}
