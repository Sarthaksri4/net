namespace backendPhram.Models;

/// <summary>
/// Order Model - Represents a customer order (shopping cart checkout)
/// Main order header containing total, status, and delivery info
/// </summary>
public class Order
{
    // Primary key - Auto-generated
    public int Id { get; set; }

    // 🔗 Foreign Key - Which user placed this order
    public int UserId { get; set; }

    // 🔗 Navigation Property - The user who placed this order
    public User User { get; set; } = null!;

    // 💰 Total amount to be paid (sum of all order items)
    public decimal TotalAmount { get; set; }

    // 📊 Order status tracking
    // Possible values: "Pending", "Confirmed", "Delivered", "Cancelled"
    public string Status { get; set; } = "Pending";

    // 📍 Delivery address for this order
    public string DeliveryAddress { get; set; } = string.Empty;

    // 📅 When order was placed
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // 📅 When order was/will be delivered (nullable - not set initially)
    public DateTime? DeliveryDate { get; set; }

    // 🔗 Navigation Property - All items in this order (line items)
    // One Order can have Many OrderItems (One-to-Many relationship)
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // 🔗 Navigation Property - Prescription for this order (if required)
    // One Order can have One Prescription (One-to-One relationship)
    // Nullable because not all orders need prescription
    public Prescription? Prescription { get; set; }
}
