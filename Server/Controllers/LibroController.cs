using BlazorBiblioteca2.Server.Context;
using BlazorBiblioteca2.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorBiblioteca2.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibroController : ControllerBase
    {
        private readonly LibroDBContext _db;
        public LibroController(LibroDBContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libro>>> Get()
        {
            var lista = await _db.Libros.ToListAsync();
            if (lista.Count == 0) return NotFound("No existen libros en la biblioteca actualmente.");
            return lista;
        }

        [HttpPost]
        public async Task<IActionResult> Post(Libro l)
        {
            try
            {
                _db.Libros.Add(l); await _db.SaveChangesAsync();
                return Ok("Se ha ingresado un nuevo libro en la Biblioteca.");
            }
            catch { return BadRequest("Error al ingresar nuevo Libro"); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Libro l)
        {
            var e = await _db.Libros.FindAsync(id);
            if (e is null) return NotFound($"Error al actualizar Libro {l.NombreLibro}");
            e.NombreLibro = l.NombreLibro; e.Autor = l.Autor;
            e.NumPaginas = l.NumPaginas; e.FechaPublicacion = l.FechaPublicacion;
            await _db.SaveChangesAsync();
            return Ok($"Se ha actualizado el libro {l.NombreLibro}");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Libros.FindAsync(id);
            if (e is null) return NotFound("Libro no encontrado");
            _db.Libros.Remove(e);
            await _db.SaveChangesAsync();
            return Ok("Libro eliminado correctamente");
        }
    }
}
