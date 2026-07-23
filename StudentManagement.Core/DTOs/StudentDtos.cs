using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Core.DTOs;

public record StudentDto(
    Guid Id,
    string Name,
    string Email,
    int Age,
    string Course,
    DateTime CreatedDate
);

public record CreateStudentDto(
    [property: Required(ErrorMessage = "Name is required")]
    [property: StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    string Name,

    [property: Required(ErrorMessage = "Email is required")]
    [property: EmailAddress(ErrorMessage = "Invalid email address")]
    [property: StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    string Email,

    [property: Range(5, 120, ErrorMessage = "Age must be between 5 and 120")]
    int Age,

    [property: Required(ErrorMessage = "Course is required")]
    [property: StringLength(100, ErrorMessage = "Course cannot exceed 100 characters")]
    string Course
);

public record UpdateStudentDto(
    [property: Required(ErrorMessage = "Name is required")]
    [property: StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    string Name,

    [property: Required(ErrorMessage = "Email is required")]
    [property: EmailAddress(ErrorMessage = "Invalid email address")]
    [property: StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    string Email,

    [property: Range(5, 120, ErrorMessage = "Age must be between 5 and 120")]
    int Age,

    [property: Required(ErrorMessage = "Course is required")]
    [property: StringLength(100, ErrorMessage = "Course cannot exceed 100 characters")]
    string Course
);
