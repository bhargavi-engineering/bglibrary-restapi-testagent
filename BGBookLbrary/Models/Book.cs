using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BGBookLbrary.Models
{
    [Table("Books")]
    public class Book
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Publisher { get; set; } = null!;

        [Required]
        [MaxLength(1000)]
        public string Authors { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string LanguageCode { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string ISBN { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string ISBN13 { get; set; } = null!; 

        [Required]
        public int PublicationYear { get; set; }

        [Required]
        public int PageCount { get; set; }


        [Required]
        [Precision(6, 2)]
        public decimal RatingAverage { get; set; }

        [Required]
        public int RatingsCount { get; set; }


        [Required]
        public int ReviewsCount { get; set; }


        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime LastModifiedDate { get; set; }

        public ICollection<Books_Genres>? Books_Genres { get; set; }
    }
}