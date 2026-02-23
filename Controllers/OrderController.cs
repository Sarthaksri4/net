using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backendPhram.Data;
using backendPhram.DTOs;
using backendPhram.Models;
using System.Security.Claims;

namespace backendPhram.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid user token" });
        }

        if (dto.Items == null || !dto.Items.Any())
        {
            return BadRequest(new { message = "Order must contain at least one item" });
        }

        var medicineIds = dto.Items.Select(i => i.MedicineId).ToList();
        var medicines = await _context.Medicines
            .Where(m => medicineIds.Contains(m.Id))
            .ToListAsync();

        if (medicines.Count != dto.Items.Count)
        {
            return BadRequest(new { message = "Some medicines not found" });
        }

        bool requiresPrescription = false;
        decimal totalAmount = 0;

        foreach (var item in dto.Items)
        {
            var medicine = medicines.First(m => m.Id == item.MedicineId);

            if (medicine.StockQuantity < item.Quantity)
            {
                return BadRequest(new { message = $"Insufficient stock for {medicine.Name}" });
            }

            if (medicine.RequiresPrescription)
            {
                requiresPrescription = true;
            }

            totalAmount += medicine.Price * item.Quantity;
        }

        if (requiresPrescription && string.IsNullOrEmpty(dto.PrescriptionImageUrl))
        {
            return BadRequest(new { message = "Prescription required for some medicines" });
        }

        var order = new Order
        {
            UserId = userId,
            TotalAmount = totalAmount,
            DeliveryAddress = dto.DeliveryAddress,
            Status = "Pending"
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        foreach (var item in dto.Items)
        {
            var medicine = medicines.First(m => m.Id == item.MedicineId);

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                MedicineId = item.MedicineId,
                Quantity = item.Quantity,
                Price = medicine.Price
            };

            _context.OrderItems.Add(orderItem);

            medicine.StockQuantity -= item.Quantity;
        }

        if (requiresPrescription && !string.IsNullOrEmpty(dto.PrescriptionImageUrl))
        {
            var prescription = new Prescription
            {
                OrderId = order.Id,
                PrescriptionImageUrl = dto.PrescriptionImageUrl,
                IsVerified = false
            };

            _context.Prescriptions.Add(prescription);
        }

        await _context.SaveChangesAsync();

        var orderResponse = new OrderResponseDto
        {
            Id = order.Id,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            DeliveryAddress = order.DeliveryAddress,
            OrderDate = order.OrderDate,
            Items = dto.Items.Select(i =>
            {
                var medicine = medicines.First(m => m.Id == i.MedicineId);
                return new OrderItemResponseDto
                {
                    MedicineId = i.MedicineId,
                    MedicineName = medicine.Name,
                    Quantity = i.Quantity,
                    Price = medicine.Price
                };
            }).ToList()
        };

        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, orderResponse);
    }

    /// <summary>
    /// GET /api/order/my - Get all orders for logged-in user
    /// Returns order history sorted by most recent first
    /// </summary>
    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders()
    {
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔐 Extract User ID from JWT Token
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid user token" });
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🗄️ Fetch Orders from Database
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var orders = await _context.Orders
            .Where(o => o.UserId == userId) // 🎯 Only this user's orders
            .Include(o => o.OrderItems) // Include related order items
            .ThenInclude(oi => oi.Medicine) // Include medicine details for each item
            .OrderByDescending(o => o.OrderDate) // 📅 Most recent orders first
            .Select(o => new OrderResponseDto
            {
                Id = o.Id,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                DeliveryAddress = o.DeliveryAddress,
                OrderDate = o.OrderDate,
                Items = o.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    MedicineId = oi.MedicineId,
                    MedicineName = oi.Medicine.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            })
            .ToListAsync();

        return Ok(orders);
    }

    /// <summary>
    /// GET /api/order/{id} - Get specific order by ID
    /// Users can only access their own orders (security check)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔐 Extract User ID from JWT Token
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid user token" });
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🗄️ Fetch Order from Database
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔒 Security: Check both order ID AND userId to prevent unauthorized access
        // User cannot access other users' orders even if they know the order ID
        var order = await _context.Orders
            .Where(o => o.Id == id && o.UserId == userId) // Double security check
            .Include(o => o.OrderItems) // Include order items
            .ThenInclude(oi => oi.Medicine) // Include medicine details
            .FirstOrDefaultAsync();

        // Order not found or doesn't belong to this user
        if (order == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 📤 Build Response DTO
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var orderResponse = new OrderResponseDto
        {
            Id = order.Id,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            DeliveryAddress = order.DeliveryAddress,
            OrderDate = order.OrderDate,
            Items = order.OrderItems.Select(oi => new OrderItemResponseDto
            {
                MedicineId = oi.MedicineId,
                MedicineName = oi.Medicine.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            }).ToList()
        };

        return Ok(orderResponse);
    }
}
