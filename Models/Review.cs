using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookBooks.Models
{
    public class Review
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [Column("book_id")]
        public int BookId { get; set; }

        [MaxLength(200)]
        [Column("title")]
        public string? Title { get; set; }

        [Required]
        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("is_spoiler")]
        public bool IsSpoiler { get; set; } = false;

        [Column("is_approved")]
        public bool IsApproved { get; set; } = true;

        [Column("approved_by")]
        public int? ApprovedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; } = null!;

        [ForeignKey("ApprovedBy")]
        public virtual User? Moderator { get; set; }

        // Propiedades calculadas
        [NotMapped]
        public string DisplayTitle => !string.IsNullOrEmpty(Title) ? Title : "Sin título";

        [NotMapped]
        public string ShortContent => Content.Length > 150 ? $"{Content[..150]}..." : Content;

        [NotMapped]
        public string StatusText => IsApproved ? "Aprobada" : "Pendiente de moderación";
    }
}