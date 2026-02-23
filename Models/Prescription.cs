namespace backendPhram.Models;

/// <summary>
/// Prescription Model - Stores prescription document uploaded by user
/// Required when ordering medicines that need doctor's prescription
/// </summary>
public class Prescription
{
    // Primary key - Auto-generated
    public int Id { get; set; }

    // 🔗 Foreign Key - Which order this prescription is for
    public int OrderId { get; set; }

    // 🔗 Navigation Property - The order requiring this prescription
    public Order Order { get; set; } = null!;

    // 🖼️ URL/Path to uploaded prescription image
    // Could be local file path or cloud storage URL (e.g., Cloudinary, AWS S3)
    public string PrescriptionImageUrl { get; set; } = string.Empty;

    // ✅ Has an admin/pharmacist verified this prescription?
    // False by default, set to true after manual verification
    public bool IsVerified { get; set; }

    // 📅 When user uploaded this prescription
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
