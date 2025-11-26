using Microsoft.EntityFrameworkCore;
using WebAPI_.Data;
using WebAPI_.Models.Common;
using WebAPI_.Models.Domain;
using WebAPI_.Models.DTOs.Clients;
using WebAPI_.Services.Common;

namespace WebAPI_.Services.Clients
{
    public class ClientService : IClientService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ClientService(ApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        // Crear cliente nuevo
        public async Task<ClientResponseDto> CreateClientAsync(ClientCreateDto dto)
        {
            var now = DateTime.UtcNow;
            var userId = _currentUser.UserId;

            var entity = new Client
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                SecondLastName = dto.SecondLastName,
                DocumentNumber = dto.DocumentNumber,
                PhoneNumber = dto.PhoneNumber,
                ReferencePhoneNumber = dto.ReferencePhoneNumber,
                Address = dto.Address,
                Gender = dto.Gender,
                Email = dto.Email,
                Status = RecordStatus.Active,
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = userId,
                UpdatedBy = userId
            };

            _context.Clients.Add(entity);
            await _context.SaveChangesAsync();

            return MapToResponseDto(entity);
        }

        // Obtener cliente por Id
        public async Task<ClientResponseDto?> GetClientByIdAsync(int id)
        {
            var entity = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.Status != RecordStatus.Deleted);

            return entity == null ? null : MapToResponseDto(entity);
        }

        // Listar todos los clientes (no eliminados)
        public async Task<IEnumerable<ClientResponseDto>> GetAllClientsAsync()
        {
            var list = await _context.Clients
                .AsNoTracking()
                .Where(c => c.Status != RecordStatus.Deleted)
                .ToListAsync();

            return list.Select(MapToResponseDto);
        }

        // Actualizar cliente
        public async Task<ClientResponseDto?> UpdateClientAsync(int id, ClientUpdateDto dto)
        {
            var entity = await _context.Clients.FindAsync(id);
            if (entity == null || entity.Status == RecordStatus.Deleted)
                return null;

            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.SecondLastName = dto.SecondLastName;
            entity.DocumentNumber = dto.DocumentNumber;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.ReferencePhoneNumber = dto.ReferencePhoneNumber;
            entity.Address = dto.Address;
            entity.Gender = dto.Gender;
            entity.Email = dto.Email;
            entity.Status = dto.Status;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync();

            return MapToResponseDto(entity);
        }

        // Eliminación lógica
        public async Task<bool> DeleteClientAsync(int id)
        {
            var entity = await _context.Clients.FindAsync(id);
            if (entity == null || entity.Status == RecordStatus.Deleted)
                return false;

            entity.Status = RecordStatus.Deleted;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync();
            return true;
        }

        // Mapear entidad a DTO de respuesta
        private static ClientResponseDto MapToResponseDto(Client c)
        {
            return new ClientResponseDto
            {
                Id = c.Id,
                FullName = $"{c.FirstName} {c.LastName} {c.SecondLastName}".Trim(),
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                Address = c.Address,
                Gender = c.Gender,
                Status = c.Status
            };
        }
    }
}
