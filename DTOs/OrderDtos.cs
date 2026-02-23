namespace backendPhram.DTOs;

/// <summary>
/// DTO for Creating Order
/// What frontend sends when user clicks "Place Order"
/// </summary>
public class CreateOrderDto
{
    // List of medicines and quantities (shopping cart items)
    public List<OrderItemDto> Items { get; set; } = new();

    // Where to deliver the order
    public string DeliveryAddress { get; set; } = string.Empty;

    // Optional prescription image URL (required if any medicine needs prescription)
    public string? PrescriptionImageUrl { get; set; }
}

/// <summary>
/// DTO for individual item in order request
/// Represents one medicine with quantity in shopping cart
/// </summary>
public class OrderItemDto
{
    // Which medicine to order
    public int MedicineId { get; set; }

    // How many units
    public int Quantity { get; set; }
}

/// <summary>
/// DTO for Order Response
/// What backend sends back after order is created/fetched
/// </summary>
public class OrderResponseDto
{
    // Order ID
    public int Id { get; set; }

    // Total amount to pay
    public decimal TotalAmount { get; set; }

    // Order status (Pending, Confirmed, Delivered, Cancelled)
    public string Status { get; set; } = string.Empty;

    // Delivery address
    public string DeliveryAddress { get; set; } = string.Empty;

    // When order was placed
    public DateTime OrderDate { get; set; }

    // List of items in this order with full details
    public List<OrderItemResponseDto> Items { get; set; } = new();
}

/// <summary>
/// DTO for Order Item in Response
/// Detailed info about each item in order (includes medicine name)
/// </summary>
public class OrderItemResponseDto
{
    // Medicine ID
    public int MedicineId { get; set; }

    // Medicine name (so frontend doesn't need separate API call)
    public string MedicineName { get; set; } = string.Empty;

    // Quantity ordered
    public int Quantity { get; set; }

    // Price at time of order (historical price, might differ from current price)
    public decimal Price { get; set; }
}
