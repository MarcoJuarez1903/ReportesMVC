using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportesMVC.Models
{
    [Table("TipoDocumentoIdentificacion")]
    public class TipoDocumentoIdentificacion
    {
        [Key]
        public int IidTipoDocumento { get; set; }

        public string? Nombre { get; set; }

        public int BHabilitado { get; set; }
    }
}
