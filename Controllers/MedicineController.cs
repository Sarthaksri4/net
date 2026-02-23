using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backendPhram.Data;
using backendPhram.DTOs;
using backendPhram.Models;

namespace backendPhram.Controllers;

/// <summary>
/// Medicine Controller - CRUD operations for medicines
/// All endpoints are PUBLIC (anyone can browse medicines)
/// Admin authentication should be added for Create/Update/Delete in production
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MedicineController : ControllerBase
{
    private readonly AppDbContext _context;

    public MedicineController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/medicine - Get all medicines with optional filtering
    /// Public endpoint - No authentication required
    /// Supports category filter and search
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId = null, [FromQuery] string? search = null)
    {
        // Start with all medicines, include Category for join
        var query = _context.Medicines.Include(m => m.Category).AsQueryable();

        // 🔍 Filter by category if provided (e.g., ?categoryId=1)
        if (categoryId.HasValue)
        {
            query = query.Where(m => m.CategoryId == categoryId.Value);
        }

        // 🔍 Search in name or description if search term provided (e.g., ?search=para)
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(m => m.Name.Contains(search) || m.Description.Contains(search));
        }

        // Execute query and map to DTO (don't expose full model to frontend)
        var medicines = await query
            .Select(m => new MedicineDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                CategoryId = m.CategoryId,
                CategoryName = m.Category.Name, // Joined from Category table
                Price = m.Price,
                StockQuantity = m.StockQuantity,
                Dosage = m.Dosage,
                Packaging = m.Packaging,
                RequiresPrescription = m.RequiresPrescription,
                ImageUrl = m.ImageUrl,
                BatchNumber = m.BatchNumber,
                ExpiryDate = m.ExpiryDate
            })
            .ToListAsync();

        return Ok(medicines);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var medicine = await _context.Medicines.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id);

        if (medicine == null)
        {
            return NotFound(new { message = "Medicine not found" });
        }

        var dto = new MedicineDto
        {
            Id = medicine.Id,
            Name = medicine.Name,
            Description = medicine.Description,
            CategoryId = medicine.CategoryId,
            CategoryName = medicine.Category.Name,
            Price = medicine.Price,
            StockQuantity = medicine.StockQuantity,
            Dosage = medicine.Dosage,
            Packaging = medicine.Packaging,
            RequiresPrescription = medicine.RequiresPrescription,
            ImageUrl = medicine.ImageUrl,
            BatchNumber = medicine.BatchNumber,
            ExpiryDate = medicine.ExpiryDate
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMedicineDto dto)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            return BadRequest(new { message = "Invalid CategoryId" });
        }

        var medicine = new Medicine
        {
            Name = dto.Name,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Dosage = dto.Dosage,
            Packaging = dto.Packaging,
            RequiresPrescription = dto.RequiresPrescription,
            ImageUrl = dto.ImageUrl,
            BatchNumber = dto.BatchNumber,
            ExpiryDate = dto.ExpiryDate
        };

        _context.Medicines.Add(medicine);
        await _context.SaveChangesAsync();

        var category = await _context.Categories.FindAsync(dto.CategoryId);

        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, new MedicineDto
        {
            Id = medicine.Id,
            Name = medicine.Name,
            Description = medicine.Description,
            CategoryId = medicine.CategoryId,
            CategoryName = category!.Name,
            Price = medicine.Price,
            StockQuantity = medicine.StockQuantity,
            Dosage = medicine.Dosage,
            Packaging = medicine.Packaging,
            RequiresPrescription = medicine.RequiresPrescription,
            ImageUrl = medicine.ImageUrl,
            BatchNumber = medicine.BatchNumber,
            ExpiryDate = medicine.ExpiryDate
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateMedicineDto dto)
    {
        var medicine = await _context.Medicines.FindAsync(id);

        if (medicine == null)
        {
            return NotFound(new { message = "Medicine not found" });
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            return BadRequest(new { message = "Invalid CategoryId" });
        }

        medicine.Name = dto.Name;
        medicine.Description = dto.Description;
        medicine.CategoryId = dto.CategoryId;
        medicine.Price = dto.Price;
        medicine.StockQuantity = dto.StockQuantity;
        medicine.Dosage = dto.Dosage;
        medicine.Packaging = dto.Packaging;
        medicine.RequiresPrescription = dto.RequiresPrescription;
        medicine.ImageUrl = dto.ImageUrl;
        medicine.BatchNumber = dto.BatchNumber;
        medicine.ExpiryDate = dto.ExpiryDate;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var medicine = await _context.Medicines.FindAsync(id);

        if (medicine == null)
        {
            return NotFound(new { message = "Medicine not found" });
        }

        _context.Medicines.Remove(medicine);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
