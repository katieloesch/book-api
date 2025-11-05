using System;
using BookApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class BooksController : ControllerBase // https://localhost:7204/api/books
    {
        private Book[] _books = new Book[]
        {
            new Book
            {
                Id = 1,
                Author = "Lauren Beukes",
                Title = "The Shining Girls",
            },
            new Book
            {
                Id = 2,
                Author = "H. G. Wells",
                Title = "The Island of Doctor Moreau",
            },
            new Book
            {
                Id = 3,
                Author = "Arthur Conan Doyle",
                Title = "A Study in Scarlet",
            },
        };

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(_books); // ok - 200
        }
    }
}
