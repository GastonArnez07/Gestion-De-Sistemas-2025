using WebAPI_.Models.DTOs.Clients;

namespace WebAPI_.Services.Clients
{
    public interface IClientService
    {
        Task<ClientResponseDto> CreateClientAsync(ClientCreateDto dto);
        Task<ClientResponseDto?> GetClientByIdAsync(int id);
        Task<IEnumerable<ClientResponseDto>> GetAllClientsAsync();
        Task<ClientResponseDto?> UpdateClientAsync(int id, ClientUpdateDto dto);
        Task<bool> DeleteClientAsync(int id);
    }
}
