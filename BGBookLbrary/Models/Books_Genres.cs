using System.ComponentModel.DataAnnotations;

namespace BGBookLbrary.Models
{
    public class Books_Genres
    {
        [Key]
        [Required]
        public int BookId { get; set; }

        [Key]
        [Required]
        public int GenreId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Book? Book { get; set; }
        public Genre? Genre { get; set; }
    }
}