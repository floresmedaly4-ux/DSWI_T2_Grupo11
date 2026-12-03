using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_GRUPO11.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public int Credito { get; set; }

        [StringLength(255)]
        public string? Descripcion { get; set; }
    }
}
