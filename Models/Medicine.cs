namespace backendPhram.Models;

/// <summary>
/// Medicine Model - Represents a medicine/drug available in the pharmacy
/// Contains all product details including pricing, stock, and prescription requirements
/// </summary>
public class Medicine
{
    // Primary key - Auto-generated
    public int Id { get; set; }

    // Medicine name (e.g., "Paracetamol 500mg")
    public string Name { get; set; } = string.Empty;

    // Detailed description of medicine usage
    public string Description { get; set; } = string.Empty;

    // 🔗 Foreign Key - Links to Category table
    public int CategoryId { get; set; }

    // 🔗 Navigation Property - The category this medicine belongs to
    public Category Category { get; set; } = null!;

    // Price per unit (stored with 2 decimal precision in database)
    public decimal Price { get; set; }

    // 📦 Available quantity in stock (reduces when order is placed)
    public int StockQuantity { get; set; }

    // Dosage information (e.g., "500mg", "10ml")
    public string Dosage { get; set; } = string.Empty;

    // Packaging details (e.g., "Strip of 10 tablets")
    public string Packaging { get; set; } = string.Empty;

    // 📋 If true, order cannot be placed without prescription upload
    public bool RequiresPrescription { get; set; }

    // Optional image URL for medicine photo
    public string? ImageUrl { get; set; }

    // 🏷️ Batch number for tracking (e.g., "BATCH2024A")
    public string BatchNumber { get; set; } = string.Empty;

    // ⏰ Expiry date - Important for medicine safety
    public DateTime ExpiryDate { get; set; }

    // When this medicine was added to system
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 🔗 Navigation Property - All order items that include this medicine
    // One Medicine can appear in Many OrderItems (One-to-Many relationship)
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
