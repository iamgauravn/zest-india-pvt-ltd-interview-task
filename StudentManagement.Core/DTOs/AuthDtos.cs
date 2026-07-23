using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Core.DTOs;

public record RegisterDto(
    [property: Required(ErrorMessage = "Username is required")]
    [property: StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
    string Username,

    [property: Required(ErrorMessage = "Email is required")]
    [property: EmailAddress(ErrorMessage = "Invalid email address")]
    [property: StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    string Email,

    [property: Required(ErrorMessage = "Password is required")]
    [property: StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    string Password
);

public record LoginDto(
    [property: Required(ErrorMessage = "Username or Email is required")]
    string UsernameOrEmail,

    [property: Required(ErrorMessage = "Password is required")]
    string Password
);

public record AuthResponseDto(
    Guid Id,
    string Username,
    string Email,
    string Token
);
