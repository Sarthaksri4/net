namespace backendPhram.DTOs;

/// <summary>
/// DTO for Creating/Updating Medicine
/// Used in POST and PUT requests - What admin sends to create medicine
/// </summary>
public class CreateMedicineDto
{
    // Medicine name (e.g., "Paracetamol 500mg")
    public string Name { get; set; } = string.Empty;

    // Detailed description/usage instructions
    public string Description { get; set; } = string.Empty;

    // ID of the category this medicine belongs to
    public int CategoryId { get; set; }

    // Price per unit
    public decimal Price { get; set; }

    // Initial stock quantity
    public int StockQuantity { get; set; }

    // Dosage info (e.g., "500mg")
    public string Dosage { get; set; } = string.Empty;

    // Packaging details (e.g., "Strip of 10 tablets")
    public string Packaging { get; set; } = string.Empty;

    // Does this medicine need prescription?
    public bool RequiresPrescription { get; set; }

    // Optional image URL
    public string? ImageUrl { get; set; }

    // Batch/Lot number for tracking
    public string BatchNumber { get; set; } = string.Empty;

    // Expiry date - important for medicine safety
    public DateTime ExpiryDate { get; set; }
}

/// <summary>
/// DTO for Medicine Response
/// Sent to frontend in GET requests - What users see
/// Includes additional info like CategoryName (joined from Category table)
/// </summary>
public class MedicineDto
{
    // Medicine ID (for ordering, updating)
    public int Id { get; set; }

    // Medicine name
    public string Name { get; set; } = string.Empty;

    // Description
    public string Description { get; set; } = string.Empty;

    // Category ID (for filtering)
    public int CategoryId { get; set; }

    // 📋 Category name (e.g., "Painkiller") - Fetched from Category table
    // This avoids frontend making separate API call to get category name
    public string CategoryName { get; set; } = string.Empty;

    // Price
    public decimal Price { get; set; }

    // Available stock
    public int StockQuantity { get; set; }

    // Dosage
    public string Dosage { get; set; } = string.Empty;

    // Packaging
    public string Packaging { get; set; } = string.Empty;

    // Prescription requirement
    public bool RequiresPrescription { get; set; }

    // Image URL
    public string? ImageUrl { get; set; }

    // Batch number
    public string BatchNumber { get; set; } = string.Empty;

    // Expiry date
    public DateTime ExpiryDate { get; set; }
}
