using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OwnersController(AppDbContext context) => _context = context;

    [HttpGet] public async Task<ActionResult<IEnumerable<Owner>>> GetOwners() => await _context.Owners.ToListAsync();

    [HttpGet("{id}")] 
    public async Task<ActionResult<Owner>> GetOwner(int id)
    {
        var owner = await _context.Owners.FindAsync(id);
        return owner == null ? NotFound() : owner;
    }

    [HttpPost]
    public async Task<ActionResult<Owner>> PostOwner(Owner owner)
    {
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetOwner), new { id = owner.Id }, owner);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutOwner(int id, Owner owner)
    {
        if (id != owner.Id) return BadRequest();
        _context.Entry(owner).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { if (!OwnerExists(id)) return NotFound(); else throw; }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOwner(int id)
    {
        var owner = await _context.Owners.FindAsync(id);
        if (owner == null) return NotFound();
        _context.Owners.Remove(owner);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool OwnerExists(int id) => _context.Owners.Any(e => e.Id == id);
}