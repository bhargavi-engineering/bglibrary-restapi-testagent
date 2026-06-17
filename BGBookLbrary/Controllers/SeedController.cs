using System.Globalization; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore; 
using CsvHelper;
using CsvHelper.Configuration;
using BGBookLbrary.Models;
using BGBookLbrary.Models.Csv; 


namespace BGBookLbrary.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SeedController : Controller
    {

        public readonly ApplicationDbContext _context;
        //public readonly ILogger _logger;
        public readonly IWebHostEnvironment _env;
        public SeedController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            //_logger = logger;
            _env = env;
        }

        [HttpPut(Name = "Seed")]
        [ResponseCache(NoStore = true)]
        public async Task<JsonResult> Put()
        {
            //Setup
            var config = new CsvConfiguration(CultureInfo.GetCultureInfo("pt-BR"))
            {
                HasHeaderRecord = true,
                Delimiter = ",",
            };
            using var reader = new StreamReader(
               System.IO.Path.Combine(_env.ContentRootPath, "Data/books_dataset.csv"));
            using var csv = new CsvReader(reader, config);
            var existingBooks = await _context.Books
               .ToDictionaryAsync(bg => bg.Id);
            var existingGenres = await _context.Genres
               .ToDictionaryAsync(d => d.GenreName);
            var now = DateTime.Now;


            //Execute
            var records = csv.GetRecords<BggRecord>();
            var skippedRows = 0;
            foreach (var record in records)
            {
                if (!record.ID.HasValue
                    || string.IsNullOrEmpty(record.Title)
                    || existingBooks.ContainsKey(record.ID.Value))
                {
                    skippedRows++;
                    continue;
                }

                var book = new Book()
                {
                    //Id = record.ID.Value,
                    Title = record.Title,
                    Publisher = record.Publisher,
                    Authors = record.Authors,
                    LanguageCode = record.LanguageCode,
                    ISBN = record.ISBN,
                    ISBN13 = record.ISBN13,
                    PageCount = record.PageCount ?? 0,
                    RatingsCount = record.RatingsCount ?? 0,
                    RatingAverage = record.RatingAverage ?? 0,
                    ReviewsCount = record.ReviewsCount ?? 0,
                    PublicationYear = record.PublicationYear ?? 0,
                    CreatedDate = now,
                    LastModifiedDate = now,
                };
                _context.Books.Add(book);

                if (!string.IsNullOrEmpty(record.Genres))
                    foreach (var genreName in record.Genres
                        .Split(';', StringSplitOptions.TrimEntries)
                        .Distinct(StringComparer.InvariantCultureIgnoreCase))
                    {
                        var genre = existingGenres.GetValueOrDefault(genreName);
                        if (genre == null)
                        {
                            genre = new Genre()
                            {
                                GenreName = genreName,
                                CreatedDate = now,
                                LastModifiedDate = now
                            };
                            _context.Genres.Add(genre);
                            existingGenres.Add(genreName, genre);
                        }
                        _context.Books_Genres.Add(new Books_Genres()
                        {
                            Book = book,
                            Genre = genre,
                            CreatedDate = now
                        });
                    }
            }

            //Save
            await _context.SaveChangesAsync();

            //Result
            return new JsonResult(new
            {
                Books = _context.Books.Count(),
                Genres = _context.Genres.Count(),
                SkippedRows = skippedRows
            });
        }
    }
}
