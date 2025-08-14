using InternLibrary.Data;
using InternLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly InternLibraryContext _context;

        public LibraryController(InternLibraryContext context)
        {
            _context = context;
        }

        // Get all books
        [HttpGet("books")]
        public async Task<ActionResult<IEnumerable<Item>>> GetAllBooks()
        {
            var books = await _context.Item
                .Where(i => i.category == itemCategory.Book)
                .ToListAsync();

            return Ok(books);
        }

        //Search books by title
        [HttpGet("books/search-title/{title}")]
        public async Task<ActionResult<IEnumerable<Item>>> SearchBooksByTitle(string title)
        {
            var books = await _context.Item
                .Where(i => i.category == itemCategory.Book &&
                           i.title.Contains(title))
                .ToListAsync();

            return Ok(books);
        }

        //Search books by author and availability
        [HttpGet("books/search")]
        public async Task<ActionResult<IEnumerable<Item>>> SearchBooks(
            [FromQuery] string author,
            [FromQuery] bool? availability)
        {
            var query = _context.Item
                .Where(i => i.category == itemCategory.Book);

            if (!string.IsNullOrEmpty(author))
            {
                query = query.Where(i => i.author.Contains(author));
            }

            if (availability.HasValue)
            {
                query = query.Where(i => i.availability == availability.Value);
            }

            var books = await query.ToListAsync();
            return Ok(books);
        }

        //Assign a book to a user
        [HttpPost("books/{bookId}/assign/{userId}")]
        public async Task<ActionResult> AssignBookToUser(int bookId, int userId)
        {
            var book = await _context.Item.FindAsync(bookId);
            var user = await _context.User.FindAsync(userId);

            if (book == null || user == null)
            {
                return NotFound("Book or user not found");
            }

            if (book.category != itemCategory.Book)
            {
                return BadRequest("Item is not a book");
            }

            if (!book.availability)
            {
                return BadRequest("Book is not available");
            }

            var transaction = new Transaction
            {
                borrowDate = DateTime.Now,
                dueDate = DateTime.Now.AddDays(14),
                itemID = bookId,
                userID = userId,
                lateFee = 0
            };

            book.availability = false;
            _context.Transaction.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(transaction);
        }

        //Get user's borrowing history
        [HttpGet("users/{userId}/borrow-history")]
        public async Task<ActionResult> GetUserBorrowHistory(int userId)
        {
            var history = await _context.Transaction
                .Include(t => t.item)
                .Where(t => t.userID == userId)
                .OrderByDescending(t => t.borrowDate)
                .Select(t => new
                {
                    t.borrowDate,
                    t.returnDate,
                    t.dueDate,
                    t.lateFee,
                    ItemTitle = t.item.title,
                    ItemAuthor = t.item.author,
                    ItemCategory = t.item.category
                })
                .ToListAsync();

            if (!history.Any())
            {
                return NotFound("No borrowing history found for this user");
            }

            return Ok(history);
        }
    }
}