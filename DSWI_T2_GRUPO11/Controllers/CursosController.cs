
using Microsoft.AspNetCore.Mvc;
using GestionCursosAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace GestionCursosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private static List<Curso> cursos = new List<Curso>
        {
            new Curso
            {
                Id = 1,
                Nombre = "Programación",
                Credito = 4,
                Descripcion = "Fundamentos de programación"
            },
            new Curso
            {
                Id = 2,
                Nombre = "Base de Datos",
                Credito = 3,
                Descripcion = "Administración de bases de datos"
            },
            new Curso
            {
                Id = 3,
                Nombre = "Desarrollo Web",
                Credito = 4,
                Descripcion = "Creación de aplicaciones web"
            }
        };

       
        [HttpGet]
        public ActionResult<List<Curso>> ObtenerCursos()
        {
            return Ok(cursos);
        }

        
        [HttpGet("{id}")]
        public ActionResult<Curso> ObtenerCursoPorId(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);

            if (curso == null)
            {
                return NotFound("No se encontró el curso.");
            }

            return Ok(curso);
        }

        
        [HttpPost]
        public ActionResult<Curso> RegistrarCurso(Curso nuevoCurso)
        {
            nuevoCurso.Id = cursos.Max(c => c.Id) + 1;

            cursos.Add(nuevoCurso);

            return CreatedAtAction(
                nameof(ObtenerCursoPorId),
                new { id = nuevoCurso.Id },
                nuevoCurso
            );
        }

        [HttpPut("{id}")]
        public ActionResult<Curso> ActualizarCurso(int id, Curso cursoActualizado)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);

            if (curso == null)
            {
                return NotFound("No se encontró el curso.");
            }

            curso.Nombre = cursoActualizado.Nombre;
            curso.Credito = cursoActualizado.Credito;
            curso.Descripcion = cursoActualizado.Descripcion;

            return Ok(curso);
        }
    }
}

