using WebAPI_.Models.Common;

namespace WebAPI_.Models.DTOs.Employees
{
    // DTO para respuestas de API (response)
    public class EmployeeResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public Gender Gender { get; set; }

        public string? PhotoUrl { get; set; }

        public bool HasSystemAccess { get; set; }

        public RecordStatus Status { get; set; }
    }
}
