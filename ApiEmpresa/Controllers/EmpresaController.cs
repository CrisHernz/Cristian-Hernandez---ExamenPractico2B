using ApiEmpresa.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiEmpresa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private static List<Empresa> empresas = new List<Empresa>
        {
            new Empresa { IdEmpresa = 1, Nombre = "Tech Solutions S.A.", Ruc = "20123456789", Direccion = "Av. Principal 123" },
            new Empresa { IdEmpresa = 2, Nombre = "Innovación Digital", Ruc = "20987654321", Direccion = "Calle Secundaria 456" }
        };

        // GET: api/empresa
        [HttpGet]
        public ActionResult<IEnumerable<Empresa>> GetAll()
        {
            return Ok(empresas);
        }

        // GET: api/empresa/5
        [HttpGet("{id}")]
        public ActionResult<Empresa> GetById(int id)
        {
            var empresa = empresas.FirstOrDefault(e => e.IdEmpresa == id);
            if (empresa == null)
                return NotFound(new { mensaje = "Empresa no encontrada" });
            return Ok(empresa);
        }

        // POST: api/empresa
        [HttpPost]
        public ActionResult<Empresa> Create([FromBody] Empresa empresa)
        {
            empresa.IdEmpresa = empresas.Count > 0 ? empresas.Max(e => e.IdEmpresa) + 1 : 1;
            empresas.Add(empresa);
            return CreatedAtAction(nameof(GetById), new { id = empresa.IdEmpresa }, empresa);
        }

        // PUT: api/empresa/5
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] Empresa empresa)
        {
            var existing = empresas.FirstOrDefault(e => e.IdEmpresa == id);
            if (existing == null)
                return NotFound(new { mensaje = "Empresa no encontrada" });

            existing.Nombre = empresa.Nombre;
            existing.Ruc = empresa.Ruc;
            existing.Direccion = empresa.Direccion;
            return Ok(existing);
        }

        // DELETE: api/empresa/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var empresa = empresas.FirstOrDefault(e => e.IdEmpresa == id);
            if (empresa == null)
                return NotFound(new { mensaje = "Empresa no encontrada" });

            empresas.Remove(empresa);
            return NoContent();
        }
    }
}
