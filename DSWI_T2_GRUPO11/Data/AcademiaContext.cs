using System;
using System.Collections.Generic;
using DSWI_T2_GRUPO11.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO11.Data;

public partial class AcademiaContext : DbContext
{
    public AcademiaContext(DbContextOptions<AcademiaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC0754C9117D");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC07FDAC3165");
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentC__3214EC07730556F6");

            entity.HasOne(d => d.Course).WithMany(p => p.StudentCourses).HasConstraintName("FK__StudentCo__Cours__3D5E1FD2");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentCourses).HasConstraintName("FK__StudentCo__Stude__3C69FB99");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
