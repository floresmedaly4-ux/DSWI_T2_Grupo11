using DSWI_T2_GRUPO11.Data;
using DSWI_T2_GRUPO11.Interfaces;
using DSWI_T2_GRUPO11.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO11.Services;

public class StudentService : IStudentService
{
    private readonly AcademiaContext _context;

    public StudentService(AcademiaContext context)
    {
        _context = context;
    }

    // 01. Listar cursos
    public async Task<List<Course>> ListarCursosAsync()
    {
        return await _context.Courses.ToListAsync();
    }

    // 02. Registrar estudiante y asignar cursos
    public async Task RegistrarEstudianteAsync(
        Student student, List<int> courseIds)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            foreach (int courseId in courseIds.Distinct())
            {
                _context.StudentCourses.Add(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}