using DSWI_T2_GRUPO11.Data;
using DSWI_T2_GRUPO11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DSWI_T2_GRUPO11.Controllers;

[ApiController]
[Route("api/Courses")]
[Route("api/Cursos")]
public class CoursesController(AcademiaContext contexto) : ControllerBase
{
    private static readonly Expression<Func<Course, Curso>> Proyectar = c => new Curso
    {
        Id = c.Id, Nombre = c.Name, Credito = c.Credit, Descripcion = c.Description
    };

    [HttpGet]
    public async Task<ActionResult<List<Curso>>> ObtenerCursos()
    {
        return Ok(await contexto.Courses.OrderBy(c => c.Id).Select(Proyectar).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Curso>> ObtenerCursoPorId(int id)
    {
        var curso = await contexto.Courses.Where(c => c.Id == id).Select(Proyectar).SingleOrDefaultAsync();
        if (curso is null) return NotFound("No se encontró el curso.");
        return Ok(curso);
    }

    [HttpPost]
    public async Task<ActionResult<Curso>> RegistrarCurso(Curso nuevoCurso)
    {
        var curso = new Course { Name = nuevoCurso.Nombre, Credit = nuevoCurso.Credito, Description = nuevoCurso.Descripcion };
        contexto.Courses.Add(curso);
        await contexto.SaveChangesAsync();
        nuevoCurso.Id = curso.Id;
        return CreatedAtAction(nameof(ObtenerCursoPorId), new { id = curso.Id }, nuevoCurso);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Curso>> ActualizarCurso(int id, Curso cursoActualizado)
    {
        var curso = await contexto.Courses.FindAsync(id);
        if (curso is null) return NotFound("No se encontró el curso.");

        curso.Name = cursoActualizado.Nombre;
        curso.Credit = cursoActualizado.Credito;
        curso.Description = cursoActualizado.Descripcion;
        await contexto.SaveChangesAsync();
        cursoActualizado.Id = id;
        return Ok(cursoActualizado);
    }
}
