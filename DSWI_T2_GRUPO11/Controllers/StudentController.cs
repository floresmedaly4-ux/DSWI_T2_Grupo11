using DSWI_T2_GRUPO11.Interfaces;
using DSWI_T2_GRUPO11.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_GRUPO11.Controllers;

// DSWI - EVALUACIÓN T2 - GRUPO 11
// Archivo: StudentController.cs

public class StudentController : Controller
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    // 01. Mostrar formulario de registro
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Courses = await _service.ListarCursosAsync();
        return View();
    }

    // 02. Registrar estudiante y cursos
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Student student, List<int> courseIds)
    {
        if (courseIds == null || courseIds.Count == 0)
        {
            ModelState.AddModelError("",
                "Seleccione al menos un curso.");
        }

        if (ModelState.IsValid && courseIds != null)
        {
            try
            {
                await _service.RegistrarEstudianteAsync(
                    student, courseIds);

                TempData["Success"] =
                    "Estudiante registrado correctamente.";

                return RedirectToAction(nameof(Create));
            }
            catch (Exception)
            {
                ModelState.AddModelError("",
                    "No se pudo registrar al estudiante.");
            }
        }

        ViewBag.Courses = await _service.ListarCursosAsync();
        return View(student);
    }
}