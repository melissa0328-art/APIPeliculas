using APIPeliculas.Models;
using APIPeliculas.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIPeliculas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PeliculasController : ControllerBase
    {
        private readonly ServicePeliculas _service;

        public PeliculasController(ServicePeliculas service)
        {
            _service = service;
        }

        // GET: api/peliculas
        [HttpGet]
        public async Task<IActionResult> GetPeliculas()
        {
            var peliculas = await _service.GetAllAsync();
            return Ok(peliculas);
        }

        // GET: api/peliculas/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPeliculaById(string id)
        {
            var pelicula = await _service.GetByIdAsync(id);
            if (pelicula == null) return NotFound(new { message = "Pelicula no encontrada" });
            return Ok(pelicula);
        }
    }
}
