namespace backendPhram.Models;

/// <summary>
/// Category Model - Medicine categories (e.g., Painkiller, Antibiotic, Fever)
/// Organizes medicines into logical groups
/// </summary>
public class Category
{
    // Primary key - Auto-generated
    public int Id { get; set; }

    // Category name (e.g., "Painkiller", "Antibiotic") - Must be unique
    public string Name { get; set; } = string.Empty;

    // Brief description of this category
    public string Description { get; set; } = string.Empty;

    // When this category was created
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 🔗 Navigation Property - All medicines in this category
    // One Category can have Many Medicines (One-to-Many relationship)
    public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
}
