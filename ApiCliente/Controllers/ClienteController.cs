using ApiCliente.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiCliente.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Nombre = "Juan", Apellido = "Pérez", Telefono = "999111222" },
            new Cliente { Id = 2, Nombre = "María", Apellido = "García", Telefono = "999333444" }
        };

        // GET: api/cliente
        [HttpGet]
        public ActionResult<IEnumerable<Cliente>> GetAll()
        {
            return Ok(clientes);
        }

        // GET: api/cliente/5
        [HttpGet("{id}")]
        public ActionResult<Cliente> GetById(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
                return NotFound(new { mensaje = "Cliente no encontrado" });
            return Ok(cliente);
        }

        // POST: api/cliente
        [HttpPost]
        public ActionResult<Cliente> Create([FromBody] Cliente cliente)
        {
            cliente.Id = clientes.Count > 0 ? clientes.Max(c => c.Id) + 1 : 1;
            clientes.Add(cliente);
            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
        }

        // PUT: api/cliente/5
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] Cliente cliente)
        {
            var existing = clientes.FirstOrDefault(c => c.Id == id);
            if (existing == null)
                return NotFound(new { mensaje = "Cliente no encontrado" });

            existing.Nombre = cliente.Nombre;
            existing.Apellido = cliente.Apellido;
            existing.Telefono = cliente.Telefono;
            return Ok(existing);
        }

        // DELETE: api/cliente/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
                return NotFound(new { mensaje = "Cliente no encontrado" });

            clientes.Remove(cliente);
            return NoContent();
        }
    }
}
