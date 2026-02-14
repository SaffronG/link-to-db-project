using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/characters")]
public class CharacterController : ControllerBase
{
    private readonly CharacterService _characterService;

    public CharacterController(CharacterService characterService)
    {
        _characterService = characterService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CharacterDTO>>> GetCharacters()
    {
        var characters = await _characterService.GetCharactersAsync();
        return Ok(characters);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCharacter(Guid id) // Fixed: Guid casing & return type
    {
        var success = await _characterService.DeleteCharacterAsync(id);

        if (!success) return NotFound();

        return NoContent(); // 204 is standard for successful deletes
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCharacter(Guid id, [FromBody] CharacterDTO characterDto) // Fixed: parameter name
    {
        if (characterDto == null) return BadRequest();

        var updatedCharacter = await _characterService.UpdateCharacterAsync(id, characterDto);

        if (updatedCharacter == null) return NotFound();

        return Ok(updatedCharacter);
    }

    [HttpPost]
    public async Task<IActionResult> AddCharacter([FromBody] CharacterDTO characterDto) // Fixed: parameter name
    {
        if (characterDto == null) return BadRequest();

        var newCharacter = await _characterService.AddCharacterAsync(characterDto);

        // This assumes your Service returns the created object with its new ID
        return CreatedAtAction(nameof(GetCharacters), new { id = newCharacter.Id }, newCharacter);
    }
}
