using Microsoft.EntityFrameworkCore;
using WebAPI_.Data;
using WebAPI_.Models.Common;
using WebAPI_.Models.Domain;
using WebAPI_.Models.DTOs.Employees;
using WebAPI_.Services.Common;

namespace WebAPI_.Services.Employees
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public EmployeeService(ApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        // Crear empleado
        public async Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeCreateDto dto)
        {
            var now = DateTime.UtcNow;
            var userId = _currentUser.UserId;

            var entity = new Employee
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
                PhotoUrl = dto.PhotoUrl,
                HasSystemAccess = dto.HasSystemAccess,
                Status = RecordStatus.Active,
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = userId,
                UpdatedBy = userId
            };

            _context.Employees.Add(entity);
            await _context.SaveChangesAsync();

            return MapToResponseDto(entity);
        }

        // Obtener por Id
        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            var entity = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id && e.Status != RecordStatus.Deleted);

            return entity == null ? null : MapToResponseDto(entity);
        }

        // Listar empleados (no eliminados)
        public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            var list = await _context.Employees
                .AsNoTracking()
                .Where(e => e.Status != RecordStatus.Deleted)
                .ToListAsync();

            return list.Select(MapToResponseDto);
        }

        // Actualizar empleado
        public async Task<EmployeeResponseDto?> UpdateEmployeeAsync(int id, EmployeeUpdateDto dto)
        {
            var entity = await _context.Employees.FindAsync(id);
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
            entity.PhotoUrl = dto.PhotoUrl;
            entity.HasSystemAccess = dto.HasSystemAccess;
            entity.Status = dto.Status;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync();

            return MapToResponseDto(entity);
        }

        // Eliminación lógica
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var entity = await _context.Employees.FindAsync(id);
            if (entity == null || entity.Status == RecordStatus.Deleted)
                return false;

            entity.Status = RecordStatus.Deleted;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = _currentUser.UserId;

            await _context.SaveChangesAsync();
            return true;
        }

        // Mapear entidad a DTO de respuesta
        private static EmployeeResponseDto MapToResponseDto(Employee e)
        {
            return new EmployeeResponseDto
            {
                Id = e.Id,
                FullName = $"{e.FirstName} {e.LastName} {e.SecondLastName}".Trim(),
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                Address = e.Address,
                Gender = e.Gender,
                PhotoUrl = e.PhotoUrl,
                HasSystemAccess = e.HasSystemAccess,
                Status = e.Status
            };
        }
    }
}
