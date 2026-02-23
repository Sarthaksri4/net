using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace backendPhram.Services;

/// <summary>
/// JWT Service - Handles JWT token generation
/// Tokens are used to authenticate users for protected APIs
/// </summary>
public class JwtService
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Constructor - IConfiguration injected to read JWT settings from appsettings.json
    /// </summary>
    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Generates a JWT token for authenticated user
    /// Token contains user info (claims) and is signed with secret key
    /// </summary>
    /// <param name="userId">User's database ID</param>
    /// <param name="email">User's email</param>
    /// <param name="fullName">User's full name</param>
    /// <returns>Encrypted JWT token string</returns>
    public string GenerateToken(int userId, string email, string fullName)
    {
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔐 STEP 1: Create Signing Key
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // Get secret key from appsettings.json and convert to bytes
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        // Create signing credentials using HMAC SHA256 algorithm
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 📦 STEP 2: Create Claims (User Info Embedded in Token)
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // Claims are key-value pairs stored inside token
        // Backend can extract these later without database query
        var claims = new[]
        {
            // User ID - Most important! Used to identify user in protected APIs
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),

            // Email address
            new Claim(ClaimTypes.Email, email),

            // Full name
            new Claim(ClaimTypes.Name, fullName),

            // Unique token ID (helps in token tracking/revocation)
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🏗️ STEP 3: Build JWT Token
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"], // Who created this token
            audience: _configuration["Jwt:Audience"], // Who can use this token
            claims: claims, // User information
            expires: DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpiryInHours"])), // When token expires
            signingCredentials: credentials // Digital signature
        );

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // 🔐 STEP 4: Convert to String & Return
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        // Serialize token to encrypted string (e.g., "eyJhbGciOiJIUzI1...")
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
