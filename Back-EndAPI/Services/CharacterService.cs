using ClassLibrary.DTOs;
using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

public class CharacterService
{
    private readonly AppDbContext _db;

    public CharacterService(AppDbContext db) => _db = db;

    public async Task<List<CharacterDTO>> GetCharactersAsync()
    {
        return await _db.Characters
            .AsNoTracking()
            .Select(e => new CharacterDTO
            {
                Id = e.Id,
                Name = e.Name,
                Class = e.Class,
                Level = e.Level,
                Health = e.Health,
                Mana = e.Mana
            })
            .ToListAsync();
    }

    // Changed return type to CharacterDTO so Controller can use it for CreatedAtAction
    public async Task<CharacterDTO> AddCharacterAsync(CharacterDTO dto) 
{
    // Fix: Changed 'Character' to 'CharacterEntity'
    var character = new CharacterEntity 
    {
        Id = Guid.NewGuid(),
        Name = dto.Name,
        Class = dto.Class,
        Level = dto.Level,
        Health = dto.Health,
        Mana = dto.Mana
    };

    _db.Characters.Add(character);
    await _db.SaveChangesAsync();

    dto.Id = character.Id;
    return dto; // Fix: Returning the DTO instead of nothing
}

    // Changed return type to CharacterDTO? to handle "NotFound" logic in Controller
    public async Task<CharacterDTO?> UpdateCharacterAsync(Guid id, CharacterDTO dto) 
    {
        var character = await _db.Characters.FindAsync(id);
        if (character == null) return null;

        // Update properties
        character.Name = dto.Name;
        character.Class = dto.Class;
        character.Level = dto.Level;
        character.Health = dto.Health;
        character.Mana = dto.Mana;

        await _db.SaveChangesAsync();

        // Return the updated DTO
        dto.Id = character.Id;
        return dto;
    }

    // Changed return type to bool so Controller knows if it should return 404
    public async Task<bool> DeleteCharacterAsync(Guid id)
    {
        var rowsAffected = await _db.Characters
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync();
        
        return rowsAffected > 0;
    }
}
