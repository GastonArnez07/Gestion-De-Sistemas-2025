using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI_.Models.DTOs.Clients;
using WebAPI_.Services.Clients;
using WebAPI_.Security; // ⬅ importa tus roles

namespace WebAPI_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Solo Admin y Ejecutivo de Ventas pueden gestionar clientes
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.SalesExecutive}")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }
        #region CRUD SECTION DE CLIENTES
        // Crear cliente
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClientCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // Validación básica

            var created = await _clientService.CreateClientAsync(dto);
            return Ok(created);
        }

        // Listar clientes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(clients);
        }

        // Obtener por Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null) return NotFound();
            return Ok(client);
        }

        // Actualizar cliente
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClientUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _clientService.UpdateClientAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // Eliminar cliente (lógica)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _clientService.DeleteClientAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Client deleted" });
        }
        #endregion
    }
}
