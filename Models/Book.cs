using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookBooks.Models
{
    public class Book
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        [Column("author")]
        public string Author { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("isbn")]
        public string? ISBN { get; set; }

        [Column("publication_date")]
        public DateTime? PublicationDate { get; set; }

        [MaxLength(200)]
        [Column("publisher")]
        public string? Publisher { get; set; }

        [Column("page_count")]
        public int? PageCount { get; set; }

        [MaxLength(10)]
        [Column("language")]
        public string Language { get; set; } = "es";

        [Column("description")]
        public string? Description { get; set; }

        [MaxLength(500)]
        [Column("cover_image_url")]
        public string? CoverImageUrl { get; set; }

        [MaxLength(100)]
        [Column("genre")]
        public string? Genre { get; set; }

        [MaxLength(100)]
        [Column("api_book_id")]
        public string? ApiBookId { get; set; } // ID del libro en APIs externas

        [Column("average_rating", TypeName = "decimal(3,2)")]
        public decimal AverageRating { get; set; } = 0.00m;

        [Column("total_ratings")]
        public int TotalRatings { get; set; } = 0;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación (relaciones)
        public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Propiedades calculadas
        [NotMapped]
        public string DisplayTitle => !string.IsNullOrEmpty(Title) ? Title : "Sin título";

        [NotMapped]
        public string AuthorAndTitle => $"{Author} - {Title}";

        [NotMapped]
        public string FormattedRating => AverageRating > 0 ? $"{AverageRating:F1}/5" : "Sin calificación";
    }
}