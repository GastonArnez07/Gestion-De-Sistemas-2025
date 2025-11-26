using System.ComponentModel.DataAnnotations;
using WebAPI_.Models.Common;

namespace WebAPI_.Models.DTOs.Clients
{
    // DTO para actualizar cliente (request)
    public class ClientUpdateDto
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
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public Gender Gender { get; set; }

        // Opcional: cambiar estado
        public RecordStatus Status { get; set; } = RecordStatus.Active;
    }
}
