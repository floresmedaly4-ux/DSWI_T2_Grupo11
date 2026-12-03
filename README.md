# Academia · Grupo 11

Abra `DSWI_T2_GutierrezMedaly.slnx` en Visual Studio con el SDK de .NET 10.

1. Ejecute `BD_Academia_T2.sql` una vez en SQL Server para crear las tres tablas y cargar los cursos iniciales.
2. La conexión `AcademiaConnection` usa por defecto la instancia de Windows `(localdb)\MSSQLLocalDB`. Si utiliza otra instancia, ajuste el servidor en la configuración local.
3. Seleccione el perfil `http` e inicie el proyecto. En la página principal, abra **Registrar estudiante y asignar cursos**.

## Modelo compartido

El proyecto usa el espacio de nombres `DSWI_T2_GRUPO11`. El contexto `DSWI_T2_GRUPO11.Data.AcademiaContext` expone `Students`, `Courses` y `StudentCourses`. Los controladores pueden solicitarlo por inyección de dependencias.

Para reproducir el Scaffold desde la Consola del Administrador de paquetes en una copia de trabajo:

```powershell
Scaffold-DbContext "Name=ConnectionStrings:AcademiaConnection" Microsoft.EntityFrameworkCore.SqlServer -Tables dbo.Students,dbo.Courses,dbo.StudentCourses -OutputDir Models -ContextDir Data -Context AcademiaContext -DataAnnotations -NoOnConfiguring -Force
```

La opción `-Force` reemplaza los archivos generados. Las entidades y el contexto ya están incluidos para ejecutar el proyecto.

## API de cursos

Con la aplicación en ejecución, abra `GestionCursosAPI.http` en el proyecto web. Las rutas `/api/Cursos` y `/api/Courses` admiten GET y POST. Para consultar o actualizar un registro, use GET o PUT en la ruta seguida de su identificador. El cuerpo JSON usa los campos `nombre`, `credito` y `descripcion`. La creación devuelve el identificador generado por SQL Server.
