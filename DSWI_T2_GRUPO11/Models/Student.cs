using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO11.Models;

[Index("Email", Name = "UQ__Students__A9D10534D880B0DE", IsUnique = true)]
public partial class Student
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [InverseProperty("Student")]
    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
