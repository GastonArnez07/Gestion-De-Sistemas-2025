using System.ComponentModel.DataAnnotations;
using WebAPI_.Models.Common;

namespace WebAPI_.Models.DTOs.Clients
{
    // DTO para crear cliente (request)
    public class ClientCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty; // Nombre

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;  // Apellido paterno

        [MaxLength(100)]
        public string? SecondLastName { get; set; }          // Apellido materno

        [Required]
        [MaxLength(20)]
        public string DocumentNumber { get; set; } = string.Empty; // CI

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty; // Celular

        [MaxLength(20)]
        public string? ReferencePhoneNumber { get; set; }     // Celular de referencia

        [MaxLength(200)]
        public string? Address { get; set; }                  // Domicilio

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;     // Correo

        [Required]
        public Gender Gender { get; set; }                    // Sexo
    }
}
