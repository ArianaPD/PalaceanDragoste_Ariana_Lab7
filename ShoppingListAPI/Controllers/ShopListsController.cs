using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists([FromQuery] string? text)
    {
        var query = _context.ShopList.AsQueryable();

        if (!string.IsNullOrWhiteSpace(text))
        {
            var normalized = text.Trim().ToLower();
            query = query.Where(s => s.Description.ToLower().Contains(normalized));
        }

        return await query
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList == null)
        {
            return NotFound();
        }

        return shopList;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int id, ShopList shopList)
    {
        if (id != shopList.ID)
        {
            return BadRequest();
        }

        var normalizedDescription = shopList.Description.Trim().ToLower();
        bool duplicateExists = await _context.ShopList
            .AnyAsync(s => s.ID != id && s.Description.ToLower() == normalizedDescription);

        if (duplicateExists)
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.Entry(shopList).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShopListExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shopList)
    {
        var normalizedDescription = shopList.Description.Trim().ToLower();
        bool duplicateExists = await _context.ShopList
            .AnyAsync(s => s.Description.ToLower() == normalizedDescription);

        if (duplicateExists)
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.ShopList.Add(shopList);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetShopList), new { id = shopList.ID }, shopList);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);
        if (shopList == null)
        {
            return NotFound();
        }

        _context.ShopList.Remove(shopList);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShopListExists(int id)
    {
        return _context.ShopList.Any(e => e.ID == id);
    }
}
