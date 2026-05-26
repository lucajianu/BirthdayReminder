using BirthdayReminder.Api.DTOs.Auth;
using BirthdayReminder.Api.Models;
using BirthdayReminder.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayReminder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly JwtService _jwtService;
    private readonly EmailService _emailService;
    private readonly IConfiguration _config;

    public AuthController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        JwtService jwtService,
        EmailService emailService,
        IConfiguration config)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _emailService = emailService;
        _config = config;
    }

    /// <summary>Register a new account and send a confirmation email.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            return Conflict(new { message = "Email is already in use." });

        var user = new AppUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        // Generate and send confirmation email
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token);
        var frontendUrl = _config["Frontend:Url"] ?? "http://localhost:4200";
        var confirmUrl = $"{frontendUrl}/confirm-email?userId={user.Id}&token={encodedToken}";
        await _emailService.SendEmailConfirmationAsync(user.Email!, confirmUrl);

        var (jwtToken, expiresAt) = _jwtService.GenerateToken(user);
        return Ok(new AuthResponse { Token = jwtToken, Email = user.Email!, ExpiresAt = expiresAt });
    }

    /// <summary>Login with email and password.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Unauthorized(new { message = "Invalid credentials." });

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
        if (!result.Succeeded)
            return Unauthorized(new { message = "Invalid credentials." });

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return Ok(new AuthResponse
        {
            Token = token,
            Email = user.Email!,
            ExpiresAt = expiresAt,
            EmailConfirmed = user.EmailConfirmed
        });
    }

    /// <summary>Confirm email address via link from the confirmation email.</summary>
    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
    {
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            return BadRequest(new { message = "Invalid confirmation link." });

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return BadRequest(new { message = "User not found." });

        if (user.EmailConfirmed)
            return Ok(new { message = "Email is already confirmed." });

        var decodedToken = Uri.UnescapeDataString(token);
        var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
        if (!result.Succeeded)
            return BadRequest(new
            {
                message = "Email confirmation failed. The link may have expired.",
                errors = result.Errors.Select(e => e.Description)
            });

        return Ok(new { message = "Email confirmed successfully! You can now log in." });
    }

    /// <summary>Resend the confirmation email.</summary>
    [HttpPost("resend-confirmation")]
    public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        // Always return OK to avoid user enumeration
        if (user == null || user.EmailConfirmed)
            return Ok(new { message = "If that email exists and is unconfirmed, a new link has been sent." });

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token);
        var frontendUrl = _config["Frontend:Url"] ?? "http://localhost:4200";
        var confirmUrl = $"{frontendUrl}/confirm-email?userId={user.Id}&token={encodedToken}";
        await _emailService.SendEmailConfirmationAsync(user.Email!, confirmUrl);

        return Ok(new { message = "If that email exists and is unconfirmed, a new link has been sent." });
    }
}
