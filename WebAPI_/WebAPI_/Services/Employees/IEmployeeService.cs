using WebAPI_.Models.DTOs.Employees;

namespace WebAPI_.Services.Employees
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeCreateDto dto);
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);
        Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync();
        Task<EmployeeResponseDto?> UpdateEmployeeAsync(int id, EmployeeUpdateDto dto);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}
