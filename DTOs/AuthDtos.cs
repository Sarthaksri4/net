namespace backendPhram.DTOs;

/// <summary>
/// DTO for User Registration
/// Receives data from frontend signup form
/// </summary>
public class RegisterDto
{
    // User's full name
    public string FullName { get; set; } = string.Empty;

    // Email address (will be used for login)
    public string Email { get; set; } = string.Empty;

    // Plain text password (will be hashed before storing)
    public string Password { get; set; } = string.Empty;

    // Contact number
    public string PhoneNumber { get; set; } = string.Empty;

    // Delivery address
    public string Address { get; set; } = string.Empty;
}

/// <summary>
/// DTO for User Login
/// Receives credentials from frontend login form
/// </summary>
public class LoginDto
{
    // User's email address
    public string Email { get; set; } = string.Empty;

    // Plain text password (will be compared with hashed password in database)
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// DTO for Authentication Response
/// Sent back to frontend after successful login/registration
/// </summary>
public class AuthResponseDto
{
    // 🔐 JWT Token - Frontend stores this and sends with each protected API call
    public string Token { get; set; } = string.Empty;

    // User's email (for display purposes)
    public string Email { get; set; } = string.Empty;

    // User's full name (for welcome message, profile display)
    public string FullName { get; set; } = string.Empty;
}
