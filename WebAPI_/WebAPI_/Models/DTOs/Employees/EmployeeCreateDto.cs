using System.ComponentModel.DataAnnotations;
using WebAPI_.Models.Common;

namespace WebAPI_.Models.DTOs.Employees
{
    // DTO para crear empleado (request)
    public class EmployeeCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? SecondLastName { get; set; }

        [Required]
        [MaxLength(20)]
        public string DocumentNumber { get; set; } = string.Empty; // CI

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ReferencePhoneNumber { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // URL o nombre de archivo de foto (opcional)
        public string? PhotoUrl { get; set; }

        // Indica si tendrá acceso al sistema
        public bool HasSystemAccess { get; set; } = false;
    }
}
