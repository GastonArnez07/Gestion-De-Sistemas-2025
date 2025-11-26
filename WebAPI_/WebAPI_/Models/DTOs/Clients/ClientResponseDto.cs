using WebAPI_.Models.Common;

namespace WebAPI_.Models.DTOs.Clients
{
    // DTO para respuestas de API (response)
    public class ClientResponseDto
    {
        public int Id { get; set; }               // Id cliente
        public string FullName { get; set; } = ""; // Nombre completo
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Address { get; set; }
        public Gender Gender { get; set; }
        public RecordStatus Status { get; set; }
    }
}
