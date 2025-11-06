using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookBooks.Models
{
    public class UserBook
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

        [Required]
        [Column("status_id")]
        public int StatusId { get; set; }

        [Column("date_added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Column("date_started")]
        public DateTime? DateStarted { get; set; }

        [Column("date_finished")]
        public DateTime? DateFinished { get; set; }

        [Column("is_favorite")]
        public bool IsFavorite { get; set; } = false;

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; } = null!;

        [ForeignKey("StatusId")]
        public virtual ReadingStatus Status { get; set; } = null!;

        // Propiedades calculadas
        [NotMapped]
        public bool IsCurrentlyReading => Status?.Name == ReadingStatus.StatusNames.Leyendo;

        [NotMapped]
        public bool IsFinished => Status?.Name == ReadingStatus.StatusNames.Leido;

        [NotMapped]
        public int? DaysReading
        {
            get
            {
                if (DateStarted == null) return null;
                var endDate = DateFinished ?? DateTime.Now;
                return (endDate - DateStarted.Value).Days;
            }
        }
    }
}