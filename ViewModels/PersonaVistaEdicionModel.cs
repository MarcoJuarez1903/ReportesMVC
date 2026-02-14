using System.ComponentModel.DataAnnotations;

namespace ReportesMVC.ViewModels
{
    public class PersonaVistaEdicionModel
    {
        public int IdPersona { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(100)]
        public string? ApPaterno { get; set; }

        [MaxLength(100)]
        public string? ApMaterno { get; set; }

        public int IidSexo { get; set; }

        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [MaxLength(100)]
        public string? Correo { get; set; }

        [MaxLength(15)]
        public string? TelefonoCelular1 { get; set; }

        public int IidTipoDocumento { get; set; }

        [MaxLength(20)]
        public string? NumeroIdentificacion { get; set; }
    }
}
 