namespace backendPhram.Models;

/// <summary>
/// OrderItem Model - Individual line item in an order (like a shopping cart item)
/// Links Order to Medicine with quantity and price at time of purchase
/// </summary>
public class OrderItem
{
    // Primary key - Auto-generated
    public int Id { get; set; }

    // 🔗 Foreign Key - Which order this item belongs to
    public int OrderId { get; set; }

    // 🔗 Navigation Property - Parent order
    public Order Order { get; set; } = null!;

    // 🔗 Foreign Key - Which medicine was ordered
    public int MedicineId { get; set; }

    // 🔗 Navigation Property - The medicine being ordered
    public Medicine Medicine { get; set; } = null!;

    // 📦 How many units of this medicine were ordered
    public int Quantity { get; set; }

    // 💰 Price per unit at the time of order
    // Stored separately because medicine price might change later
    // This preserves historical pricing
    public decimal Price { get; set; }
}
