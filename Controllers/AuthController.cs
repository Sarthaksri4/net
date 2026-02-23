using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backendPhram.Data;
using backendPhram.DTOs;
using backendPhram.Models;
using backendPhram.Services;
using BCrypt.Net;

namespace backendPhram.Controllers;

/// <summary>
/// Authentication Controller - Handles user registration and login
/// All endpoints are public (no [Authorize] attribute needed)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    /// <summary>
    /// Constructor - Dependencies injected via DI
    /// </summary>
    public AuthController(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    /// <summary>
    /// POST /api/auth/register - Register new user
    /// Creates account and returns JWT token automatically (auto-login)
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // ✅ STEP 1: Check if Email Already Exists
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // Email must be unique (handled by database unique constraint too)
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
        {
            return BadRequest(new { message = "Email already exists" });
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔐 STEP 2: Hash Password & Create User
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // NEVER store plain text passwords!
        // BCrypt creates a secure one-way hash
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // 🔒 Hash password
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address
        };

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 💾 STEP 3: Save to Database
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        _context.Users.Add(user);
        await _context.SaveChangesAsync(); // User ID generated here

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🎫 STEP 4: Generate JWT Token (Auto-login)
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // User doesn't need to login separately after signup
        var token = _jwtService.GenerateToken(user.Id, user.Email, user.FullName);

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 📤 STEP 5: Return Token and User Info
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        return Ok(new AuthResponseDto
        {
            Token = token, // Frontend stores this in localStorage/sessionStorage
            Email = user.Email,
            FullName = user.FullName
        });
    }

    /// <summary>
    /// POST /api/auth/login - User login
    /// Validates credentials and returns JWT token
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔍 STEP 1: Find User by Email
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔐 STEP 2: Verify Password
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // BCrypt.Verify compares plain text password with hashed password
        // Returns true only if they match
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            // Don't specify whether email or password is wrong (security best practice)
            return Unauthorized(new { message = "Invalid email or password" });
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🎫 STEP 3: Generate JWT Token
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var token = _jwtService.GenerateToken(user.Id, user.Email, user.FullName);

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 📤 STEP 4: Return Token and User Info
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        return Ok(new AuthResponseDto
        {
            Token = token, // Frontend stores this for future API calls
            Email = user.Email,
            FullName = user.FullName
        });
    }
}
