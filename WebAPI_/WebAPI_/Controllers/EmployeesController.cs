using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI_.Models.DTOs.Employees;
using WebAPI_.Services.Employees;
using WebAPI_.Security; // ⬅ importa tus roles

namespace WebAPI_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Solo Admin y Ejecutivo de Ventas pueden acceder a este controller
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.SalesExecutive}")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        #region SECCION DE CRUDS

        // Crear empleado
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _employeeService.CreateEmployeeAsync(dto);
            return Ok(created);
        }

        // Listar empleados
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _employeeService.GetAllEmployeesAsync();
            return Ok(list);
        }

        // Obtener por Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        // Actualizar empleado
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _employeeService.UpdateEmployeeAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // Eliminar empleado (lógica)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _employeeService.DeleteEmployeeAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Employee deleted" });
        }

        #endregion
    }
}
