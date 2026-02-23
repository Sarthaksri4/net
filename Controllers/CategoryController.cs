using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backendPhram.Data;
using backendPhram.Models;

namespace backendPhram.Controllers;

/// <summary>
/// Category Controller - Manages medicine categories
/// Public endpoints for browsing categories
/// Create should be protected with [Authorize(Roles = "Admin")] in production
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoryController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/category - Get all categories
    /// Used in frontend dropdown for medicine filtering
    /// Public access - anyone can view categories
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Fetch all categories from database
        var categories = await _context.Categories.ToListAsync();
        return Ok(categories);
    }

    /// <summary>
    /// POST /api/category - Create new category
    /// Should be admin-only in production
    /// Ensures category names are unique
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category category)
    {
        // ✅ Check if category name already exists (case-sensitive)
        if (await _context.Categories.AnyAsync(c => c.Name == category.Name))
        {
            return BadRequest(new { message = "Category already exists" });
        }

        // 💾 Add new category to database
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        // Return 201 Created with new category data
        return CreatedAtAction(nameof(GetAll), new { id = category.Id }, category);
    }
}
