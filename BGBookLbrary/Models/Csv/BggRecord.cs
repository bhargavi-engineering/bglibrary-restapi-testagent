using CsvHelper.Configuration.Attributes;

namespace BGBookLbrary.Models.Csv
{
    public class BggRecord
    {
        [Name("bookID")]
        public int? ID { get; set; }

        [Name("title")]
        public string? Title { get; set; }

        [Name("authors")]
        public string? Authors { get; set; }

        [Name("average_rating")]
        public decimal? RatingAverage { get; set; }

        [Name("isbn")]
        public string? ISBN { get; set; }

        [Name("isbn13")]
        public string? ISBN13 { get; set; }

        [Name("language_code")]
        public string? LanguageCode { get; set; }

        [Name("num_pages")]
        public int? PageCount { get; set; }

        [Name("ratings_count")]
        public int? RatingsCount { get; set; }

        [Name("text_reviews_count")]
        public int? ReviewsCount { get; set; }

        [Name("publisher")]
        public string? Publisher { get; set; }

        [Name("publication_year")]        
        public int? PublicationYear { get; set; }

        [Name("genres")]
        public string? Genres { get; set; }



    }
}
