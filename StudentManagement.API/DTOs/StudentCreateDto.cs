using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs;

public class StudentCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Age { get; set; }

    [Required]
    public string Course { get; set; } = string.Empty;
}