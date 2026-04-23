using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestBookFirst.Data;
using TestBookFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace TestBookFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AddDb _db;
        public BookController(AddDb db) 
        {
           this._db = db;
        }

        //Create Book
        [HttpPost]
        public string CreateBook(Book book)
        {
            _db.books.Add(book);
            _db.SaveChanges();
            return "Book Created Sucesssfully";
        }

        //Show all Books
        [HttpGet]
        public ActionResult<List<Book>> GetAllBooks()
        {
            Console.WriteLine("Before Where : ");
            //var book = _db.books.ToList();
            var book = _db.books.Where(book => book.price > 400).ToList();
            Console.WriteLine("After Where : ");
            if (book == null)
            {
                return NotFound("Book's not Exist");
            }
            //return _db.books.ToList();
            return Ok(book);
        }

        //Show Book by Id
        [HttpGet("{id:int}")]
        public ActionResult<Book> GetABook(int id)
        {
            //return $"{id}.Book";
            var book = _db.books.AsNoTracking().FirstOrDefault(book => book.Id == id);

            if (book == null)
            {
                return NotFound("Book not Found");
            }
            return Ok(book);
        }

        //Update book by Id
        [HttpPut("{id:int}")]
        public ActionResult<Book> UpdateBook(Book newbook, int id)
        {
            var book = _db.books.Find(id);

            if (book == null)
            {
                return NotFound("Book not Found");
            }

            book.Author = newbook.Author;
            book.price = newbook.price;
            book.Description = newbook.Description;
            book.Name = newbook.Name;
            _db.SaveChanges();
            return Ok(book);
        }

        //Delete book by Id
        [HttpDelete("{id:int}")]
        public ActionResult DeleteBook(int id)
        {
            var book = (_db.books.Find(id));

            if (book == null)
            {
                return NotFound("Book Not Found");
            }

            _db.books.Remove(book);
            _db.SaveChanges();

            //return Ok("book");
            return NoContent();
        }
    }
}
