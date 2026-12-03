namespace GestionCursosAPI.Models
{
    public class Curso
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int Credito { get; set; }

        public string? Descripcion { get; set; }
    }
}
