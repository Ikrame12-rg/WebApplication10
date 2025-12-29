using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication10.Data;
using WebApplication10.Models;
using WebApplication10.DTOs;




[ApiController]
[Authorize]
[Route("notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    // Helper to get logged-in user ID from JWT
    private int UserId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // --------------------
    // GET /notes
    // --------------------
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetNotes()
    {
        return await _db.Notes
            .Where(n => n.UserId == UserId)
            .ToListAsync();
    }

    // --------------------
    // POST /notes
    // --------------------
    [HttpPost]
    public async Task<ActionResult<Note>> CreateNote(NoteDto dto)
    {
        var note = new Note
        {
            Content = dto.Content,
            UserId = UserId
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return Ok(note);
    }

    // --------------------
    // PUT /notes/{id}
    // --------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote(int id, NoteDto dto)
    {
        var note = await _db.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == UserId);

        if (note == null)
            return NotFound();

        note.Content = dto.Content;
        await _db.SaveChangesAsync();

        return Ok(note);
    }

    // --------------------
    // DELETE /notes/{id}
    // --------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var note = await _db.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == UserId);

        if (note == null)
            return NotFound();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
