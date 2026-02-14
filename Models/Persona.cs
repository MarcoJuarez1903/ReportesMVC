using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportesMVC.Models
{
    [Table("Persona")]
    public class Persona
    {
        [Key]
        [Column("IIDPERSONA")]
        public int IdPersona { get; set; }

        [Column("NUMEROIDENTIFICACION")]
        [MaxLength(20)]
        public string? NumeroIdentificacion { get; set; }

        [Column("NOMBRE")]
        [MaxLength(100)]
        public string? Nombre { get; set; }

        [Column("APPATERNO")]
        [MaxLength(100)]
        public string? ApPaterno { get; set; }

        [Column("APMATERNO")]
        [MaxLength(100)]
        public string? ApMaterno { get; set; }

        [Column("IIDSEXO")]
        public int? IidSexo { get; set; }

        [Column("CORREO")]
        [MaxLength(100)]
        public string? Correo { get; set; }

        [Column("TELEFONOOCELULAR1")]
        [MaxLength(15)]
        public string? TelefonoCelular1 { get; set; }

        [Column("TELEFONOOCELULAR2")]
        [MaxLength(15)]
        public string? TelefonoCelular2 { get; set; }

        [Column("CALLE")]
        [MaxLength(50)]
        public string? Calle { get; set; }

        [Column("NEXTERIOR")]
        [MaxLength(25)]
        public string? NExterior { get; set; }

        [Column("NINTERIOR")]
        [MaxLength(25)]
        public string? NInterior { get; set; }

        [Column("COLONIA")]
        [MaxLength(25)]
        public string? Colonia { get; set; }

        [Column("CP")]
        [MaxLength(25)]
        public string? Cp { get; set; }

        [Column("MUNICIPIOPAIS")]
        [MaxLength(50)]
        public string? MunicipioAis { get; set; }

        [Column("ESTADOPAIS")]
        [MaxLength(50)]
        public string? EstadoAis { get; set; }

        [Column("IIDTIPODOCUMENTO")]
        public int? IidTipoDocumento { get; set; }

        [Column("NUMEROREGISTROUNICOCONTRIBUYENTE")]
        [MaxLength(30)]
        public string? NumeroRegistroUnicoContribuyente { get; set; }

        [Column("NOMBREFOTO")]
        [MaxLength(50)]
        public string? NombreFoto { get; set; }

        [Column("BHABILITADO")]
        public int? BHabilitado { get; set; }
    }
}
