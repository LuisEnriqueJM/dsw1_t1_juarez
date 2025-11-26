using dsw1_t1_juarez.Data;
using dsw1_t1_juarez.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dsw1_t1_juarez.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        // Inyección de dependencia del contexto de la base de datos
        private readonly AcademiaContext _context;

        // Constructor que recibe el contexto de la base de datos
        public CursosController(AcademiaContext context)
        {
            _context = context;
        }

        // GET: api/Cursos/nivel/{nivelAcademicoId}
        // Método para listar cursos filtrados por nivel académico
        [HttpGet("nivel/{nivelAcademicoId}")]
        public async Task<ActionResult<IEnumerable<Curso>>> ListarCursosPorNivel(int nivelAcademicoId)
        {
            // Consultar cursos usando LINQ filtrando por nivel académico
            var cursos = await _context.Cursos
                .Where(c => c.NivelAcademicoId == nivelAcademicoId)
                .Include(c => c.NivelAcademico)
                .ToListAsync();

            // Si no se encuentran cursos, retornar lista vacía
            if (cursos == null || cursos.Count == 0)
            {
                return Ok(new List<Curso>());
            }

            return Ok(cursos);
        }

        // GET: api/Cursos
        // Método adicional para listar todos los cursos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
        {
            return await _context.Cursos
                .Include(c => c.NivelAcademico)
                .ToListAsync();
        }

        // GET: api/Cursos/{id}
        // Método adicional para obtener un curso por id
        [HttpGet("{id}")]
        public async Task<ActionResult<Curso>> GetCurso(int id)
        {
            var curso = await _context.Cursos
                .Include(c => c.NivelAcademico)
                .FirstOrDefaultAsync(c => c.CursoId == id);

            return curso == null ? NotFound() : Ok(curso);
        }

        // POST: api/Cursos
        // Método para crear un nuevo curso
        [HttpPost]
        public async Task<ActionResult<Curso>> CrearCurso(Curso curso)
        {
            // Validar que el modelo sea válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el nivel académico existe
            var nivelAcademico = await _context.NivelesAcademicos
                .FindAsync(curso.NivelAcademicoId);

            if (nivelAcademico == null)
            {
                return BadRequest(new { message = "El nivel académico especificado no existe." });
            }

            // Verificar que no exista un curso con el mismo código
            var cursoExistente = await _context.Cursos
                .FirstOrDefaultAsync(c => c.CodigoCurso == curso.CodigoCurso);

            if (cursoExistente != null)
            {
                return BadRequest(new { message = "Ya existe un curso con el código especificado." });
            }

            // Agregar el curso a la base de datos
            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();

            // Cargar el nivel académico para retornarlo en la respuesta
            await _context.Entry(curso).Reference(c => c.NivelAcademico).LoadAsync();

            // Retornar el curso creado con la URL de acceso
            return CreatedAtAction(nameof(GetCurso), new { id = curso.CursoId }, curso);
        }

        // PUT: api/Cursos/{id}
        // Método para actualizar un curso existente
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCurso(int id, Curso curso)
        {
            // Validar que el ID coincida
            if (id != curso.CursoId)
            {
                return BadRequest(new { message = "El ID del curso no coincide." });
            }

            // Validar que el modelo sea válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el curso existe
            var cursoExistente = await _context.Cursos.FindAsync(id);
            if (cursoExistente == null)
            {
                return NotFound(new { message = "El curso no existe." });
            }

            // Verificar que el nivel académico existe
            var nivelAcademico = await _context.NivelesAcademicos
                .FindAsync(curso.NivelAcademicoId);

            if (nivelAcademico == null)
            {
                return BadRequest(new { message = "El nivel académico especificado no existe." });
            }

            // Verificar que no exista otro curso con el mismo código
            var cursoConMismoCodigo = await _context.Cursos
                .FirstOrDefaultAsync(c => c.CodigoCurso == curso.CodigoCurso && c.CursoId != id);

            if (cursoConMismoCodigo != null)
            {
                return BadRequest(new { message = "Ya existe otro curso con el código especificado." });
            }

            // Actualizar las propiedades del curso
            cursoExistente.CodigoCurso = curso.CodigoCurso;
            cursoExistente.NombreCurso = curso.NombreCurso;
            cursoExistente.Creditos = curso.Creditos;
            cursoExistente.HorasSemanales = curso.HorasSemanales;
            cursoExistente.NivelAcademicoId = curso.NivelAcademicoId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await CursoExists(id))
                {
                    return NotFound(new { message = "El curso no existe." });
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // Método auxiliar para verificar si un curso existe
        private async Task<bool> CursoExists(int id)
        {
            return await _context.Cursos.AnyAsync(e => e.CursoId == id);
        }
    }
}
