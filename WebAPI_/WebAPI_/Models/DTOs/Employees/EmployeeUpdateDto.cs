using System.ComponentModel.DataAnnotations;
using WebAPI_.Models.Common;

namespace WebAPI_.Models.DTOs.Employees
{
    // DTO para actualizar empleado (request)
    public class EmployeeUpdateDto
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
        public string DocumentNumber { get; set; } = string.Empty;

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

        public string? PhotoUrl { get; set; }

        public bool HasSystemAccess { get; set; } = false;

        // Permite cambiar el estado (Activo, Inactivo, Eliminado, etc.)
        public RecordStatus Status { get; set; } = RecordStatus.Active;
    }
}
