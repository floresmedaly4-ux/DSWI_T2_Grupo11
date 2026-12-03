using DSWI_T2_GRUPO11.Models;

namespace DSWI_T2_GRUPO11.Interfaces;

// DSWI - EVALUACIÓN T2 - GRUPO 11
// Archivo: IStudentService.cs

public interface IStudentService
{
    // 01. Listar cursos disponibles
    Task<List<Course>> ListarCursosAsync();

    // 02. Registrar estudiante y asignar cursos
    Task RegistrarEstudianteAsync(
        Student student,
        List<int> courseIds);
}