using System.ComponentModel.DataAnnotations;
using WebAPI_.Models.Common;
using WebAPI_.Models.Identity;

namespace WebAPI_.Models.Domain
{
    // Empleado de la empresa (incluye mano de obra y personal con acceso al sistema)
    public class Employee : AuditableEntity
    {
        public int Id { get; set; }

        // Nombre(s) del empleado
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar {1} caracteres")]
        public string FirstName { get; set; } = string.Empty;

        // Primer apellido del empleado
        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        // Segundo apellido del empleado
        [StringLength(100)]
        public string? SecondLastName { get; set; }

        // Número de documento (CI)
        [Required(ErrorMessage = "El número de documento es obligatorio")]
        [StringLength(20)]
        public string DocumentNumber { get; set; } = string.Empty;

        // Número de celular principal
        [Required(ErrorMessage = "El número de celular es obligatorio")]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        // Número de referencia (contacto alternativo)
        [StringLength(20)]
        public string? ReferencePhoneNumber { get; set; }

        // Dirección / domicilio
        [StringLength(250)]
        public string? Address { get; set; }

        // Sexo del empleado
        [Required]
        public Gender Gender { get; set; }

        // Correo electrónico del empleado
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Ruta o URL de la foto del empleado
        public string? PhotoUrl { get; set; }

        // Indica si este empleado debe tener acceso al sistema
        public bool HasSystemAccess { get; set; } = false;

        // Relación 1:1 con el usuario del sistema (si aplica)
        public ApplicationUser? User { get; set; }
    }
}
