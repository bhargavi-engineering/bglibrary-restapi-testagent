using Microsoft.EntityFrameworkCore; 

namespace BGBookLbrary.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>(); 
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Books_Genres> Books_Genres => Set<Books_Genres>();
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Books_Genres>()
                        .HasKey(i => new { i.BookId, i.GenreId });

            modelBuilder.Entity<Books_Genres>()
                        .HasOne(x => x.Book)
                        .WithMany(y => y.Books_Genres)
                        .HasForeignKey(f => f.BookId)
                        .IsRequired()
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Books_Genres>()
                        .HasOne(o => o.Genre)
                        .WithMany(m => m.Books_Genres)
                        .HasForeignKey(f => f.GenreId)
                        .IsRequired()
                        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
