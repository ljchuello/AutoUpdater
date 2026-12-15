using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.DataCloud
{
    [Table("AdmUsuario")]
    public class AdmUsuario
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Contrasenia { get; set; } = string.Empty;

        public string Token {  get; set; } = string.Empty;

        public bool Estado { get; set; }
    }
}
