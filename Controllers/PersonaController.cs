using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesMVC.Data;
using ReportesMVC.Models;
using ReportesMVC.ViewModels;

namespace ReportesMVC.Controllers
{
    [Authorize]
    public class PersonaController : Controller
    {
        private readonly ReportesDbContext _db;

        public PersonaController(ReportesDbContext db)
        {
            _db = db;
        }

        // Listado completo (sin paginación backend)
        public IActionResult Index()
        {
            var personas = _db.Personas
                .OrderBy(p => p.IdPersona)
                .ToList();

            return View(personas);
        }

        // Devuelve una persona por id
        [HttpGet]
        public IActionResult Obtener(int id)
        {
            var persona = _db.Personas
                .FirstOrDefault(p => p.IdPersona == id);

            if (persona == null)
                return NotFound();

            return Json(persona);
        }

        // Actualiza directamente la entidad
        [HttpPost]
        public async Task<IActionResult> Actualizar([FromBody] PersonaVistaEdicionModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var persona = await _db.Personas
                .FirstOrDefaultAsync(p => p.IdPersona == model.IdPersona);

            if (persona == null)
                return NotFound();

            // Mapear ViewModel → Entidad
            MapearModeloAEntidad(model, persona);

            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Persona actualizada correctamente" });
        }

        private void MapearModeloAEntidad(PersonaVistaEdicionModel model, Persona persona)
        {
            persona.Nombre = model.Nombre?.Trim();
            persona.ApPaterno = model.ApPaterno?.Trim();
            persona.ApMaterno = model.ApMaterno?.Trim();
            persona.IidSexo = model.IidSexo;
            persona.Correo = model.Correo?.Trim();
            persona.TelefonoCelular1 = model.TelefonoCelular1?.Trim();
            persona.IidTipoDocumento = model.IidTipoDocumento;
            persona.NumeroIdentificacion = model.NumeroIdentificacion?.Trim();
        }


        // Combos simples
        public IActionResult ObtenerSexos()
        {
            return Json(_db.Sexos
                .Where(x => x.BHabilitado == 1)
                .ToList());
        }

        public IActionResult ObtenerTiposDocumento()
        {
            return Json(_db.TipoDocumentoIdentificacion
                .Where(x => x.BHabilitado == 1)
                .ToList());
        }
    }
}
