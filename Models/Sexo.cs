using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportesMVC.Models
{
    [Table("Sexo")]
    public class Sexo
    {
        [Key]
        public int IidSexo { get; set; }

        public string? Nombre { get; set; }

        public int BHabilitado { get; set; }
    }
}
