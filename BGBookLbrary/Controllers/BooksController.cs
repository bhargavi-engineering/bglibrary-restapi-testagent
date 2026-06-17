using Microsoft.AspNetCore.Mvc;
using BGBookLbrary.Models;
using BGBookLbrary.DTO;
using Microsoft.EntityFrameworkCore;

namespace BGBookLbrary.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BooksController> _logger;

        public BooksController(ApplicationDbContext context, ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger; 
        }

        [HttpGet(Name = "GetBooks")]
        [ResponseCache(Location = ResponseCacheLocation.Any, Duration = 60)]
        public async Task<RestDTO<Book[]>> Get(int pageIndex = 0, int pageSize = 10)
        {
            var query = _context.Books.Skip(pageIndex*pageSize).Take(pageSize);
            return new RestDTO<Book[]>()
            {
                Data = await query.ToArrayAsync(),
                PageIndex = pageIndex,
                PageSize = pageSize, 
                RecordCount = await _context.Books.CountAsync(),
                Links = new List<LinkDTO>()
                {
                    new LinkDTO(
                        Url.Action(null, "Books", new {pageIndex, pageSize}, Request.Scheme)!,
                        "self",
                        "GET")
                }
            }; 
            
        }
    }
}
