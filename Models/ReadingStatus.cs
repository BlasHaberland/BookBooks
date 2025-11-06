using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookBooks.Models
{
    public class ReadingStatus
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("description")]
        public string? Description { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación
        public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();

        // Constantes para los estados
        public static class StatusNames
        {
            public const string PorLeer = "por_leer";
            public const string Leyendo = "leyendo";
            public const string Leido = "leido";
            public const string Abandonado = "abandonado";
        }
    }
}