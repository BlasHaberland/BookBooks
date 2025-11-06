using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookBooks.Models
{
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Column("first_name")]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        [Required(ErrorMessage = "El apellido es obligatorio")]
        [Column("last_name")]
        public string? LastName { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("role")]
        public string Role { get; set; } = "user"; // "user" o "moderator"

        [MaxLength(255)]
        [Column("profile_image")]
        public string? ProfileImage { get; set; }

        [Column("bio")]
        public string? Bio { get; set; }

        [Column("date_joined")]
        public DateTime DateJoined { get; set; } = DateTime.Now;

        [Column("last_login")]
        public DateTime? LastLogin { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegación (relaciones)
        public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Review> ApprovedReviews { get; set; } = new List<Review>();

        // Propiedades calculadas
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();

        [NotMapped]
        public bool IsModerator => Role.Equals("moderator", StringComparison.OrdinalIgnoreCase);
    }
}