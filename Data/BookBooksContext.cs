using Microsoft.EntityFrameworkCore;
using BookBooks.Models;

namespace BookBooks.Data
{
    public class BookBooksContext : DbContext
    {
        public BookBooksContext(DbContextOptions<BookBooksContext> options) : base(options)
        {
        }

        // DbSets - Representan las tablas en la base de datos
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<ReadingStatus> ReadingStatuses { get; set; }
        public DbSet<UserBook> UserBooks { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la tabla Users
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Role).HasDefaultValue("user");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // Configuración de la tabla Books
            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("books");
                entity.HasIndex(e => e.ISBN).IsUnique();
                entity.HasIndex(e => e.Title);
                entity.HasIndex(e => e.Author);
                entity.HasIndex(e => e.Genre);
                entity.Property(e => e.AverageRating)
                    .HasPrecision(3, 2)
                    .HasDefaultValue(0.00m);
                entity.Property(e => e.TotalRatings).HasDefaultValue(0);
                entity.Property(e => e.Language).HasDefaultValue("es");
            });

            // Configuración de la tabla ReadingStatuses
            modelBuilder.Entity<ReadingStatus>(entity =>
            {
                entity.ToTable("reading_statuses");
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Configuración de la tabla UserBooks
            modelBuilder.Entity<UserBook>(entity =>
            {
                entity.ToTable("user_books");
                entity.HasIndex(e => new { e.UserId, e.BookId }).IsUnique();

                // Relaciones
                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserBooks)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Book)
                    .WithMany(b => b.UserBooks)
                    .HasForeignKey(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Status)
                    .WithMany(s => s.UserBooks)
                    .HasForeignKey(e => e.StatusId);
            });

            // Configuración de la tabla Ratings
            modelBuilder.Entity<Rating>(entity =>
            {
                entity.ToTable("ratings");
                entity.HasIndex(e => new { e.UserId, e.BookId }).IsUnique();

                // Relaciones
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Ratings)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Book)
                    .WithMany(b => b.Ratings)
                    .HasForeignKey(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de la tabla Reviews
            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("reviews");
                entity.HasIndex(e => new { e.UserId, e.BookId }).IsUnique();
                entity.HasIndex(e => e.IsApproved);
                entity.Property(e => e.IsApproved).HasDefaultValue(true);

                // Relaciones
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Reviews)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Book)
                    .WithMany(b => b.Reviews)
                    .HasForeignKey(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Moderator)
                    .WithMany(u => u.ApprovedReviews)
                    .HasForeignKey(e => e.ApprovedBy)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Datos iniciales (Seed Data)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Estados de lectura iniciales
            modelBuilder.Entity<ReadingStatus>().HasData(
                new ReadingStatus { Id = 1, Name = "por_leer", Description = "Libros que el usuario quiere leer" },
                new ReadingStatus { Id = 2, Name = "leyendo", Description = "Libros que el usuario está leyendo actualmente" },
                new ReadingStatus { Id = 3, Name = "leido", Description = "Libros que el usuario ya terminó de leer" },
                new ReadingStatus { Id = 4, Name = "abandonado", Description = "Libros que el usuario dejó de leer" }
            );

            // Usuario administrador inicial
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@bookbooks.com",
                    PasswordHash = "$2a$11$dummy.hash.for.development", // En producción, usar hash real
                    FirstName = "Administrador",
                    LastName = "Sistema",
                    Role = "moderator",
                    DateJoined = DateTime.Now,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                }
            );
        }
    }
}