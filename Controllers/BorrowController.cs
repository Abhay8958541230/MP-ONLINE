using LMSystem.Models;
using LMSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class BorrowController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Borrow/Create
        public async Task<IActionResult> Create(int? bookId)
        {
            if (bookId == null || bookId == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided for borrowing.";
                return View("NotFound");
            }

            try
            {
                var book = await _context.Books12.FindAsync(bookId);

                if (book == null)
                {
                    TempData["ErrorMessage"] = $"No book found with ID {bookId}.";
                    return View("NotFound");
                }

                if (!book.IsAvailable)
                {
                    TempData["ErrorMessage"] = $"The book '{book.Title}' is not available.";
                    return View("NotAvailable");
                }

                BorrowViewModel model = new BorrowViewModel
                {
                    BookId = book.BookId,
                    BookTitle = book.Title
                };

                return View(model);
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred while loading the borrow page.";
                return View("Error");
            }
        }

        // POST: Borrow/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var book = await _context.Books12.FindAsync(model.BookId);

                if (book == null)
                {
                    TempData["ErrorMessage"] = "Book not found.";
                    return View("NotFound");
                }

                if (!book.IsAvailable)
                {
                    TempData["ErrorMessage"] = "Book is already borrowed.";
                    return View("NotAvailable");
                }

                BorrowRecord borrowRecord = new BorrowRecord
                {
                    BookId = book.BookId,
                    BorrowerName = model.BorrowerName,
                    BorrowerEmail = model.BorrowerEmail,
                    Phone = model.Phone,
                    BorrowDate = DateTime.UtcNow
                };

                book.IsAvailable = false;

                _context.BorrowRecords12.Add(borrowRecord);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Successfully borrowed '{book.Title}'.";

                return RedirectToAction("Index", "Books");
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred while borrowing the book.";
                return View("Error");
            }
        }

        // GET: Borrow/Return
        public async Task<IActionResult> Return(int? borrowRecordId)
        {
            if (borrowRecordId == null || borrowRecordId == 0)
            {
                TempData["ErrorMessage"] = "Borrow Record ID was not provided.";
                return View("NotFound");
            }

            try
            {
                var borrowRecord = await _context.BorrowRecords12
                    .Include(br => br.Book)
                    .FirstOrDefaultAsync(br => br.BorrowRecordId == borrowRecordId);

                if (borrowRecord == null)
                {
                    TempData["ErrorMessage"] = "Borrow record not found.";
                    return View("NotFound");
                }

                if (borrowRecord.ReturnDate != null)
                {
                    TempData["ErrorMessage"] = "This book has already been returned.";
                    return View("AlreadyReturned");
                }

                ReturnViewModel model = new ReturnViewModel
                {
                    BorrowRecordId = borrowRecord.BorrowRecordId,
                    BookTitle = borrowRecord.Book?.Title,
                    BorrowerName = borrowRecord.BorrowerName,
                    BorrowDate = borrowRecord.BorrowDate
                };

                return View(model);
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred while loading the return page.";
                return View("Error");
            }
        }

        // POST: Borrow/Return
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(ReturnViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var borrowRecord = await _context.BorrowRecords12
                    .Include(br => br.Book)
                    .FirstOrDefaultAsync(br => br.BorrowRecordId == model.BorrowRecordId);

                if (borrowRecord == null)
                {
                    TempData["ErrorMessage"] = "Borrow record not found.";
                    return View("NotFound");
                }

                if (borrowRecord.ReturnDate != null)
                {
                    TempData["ErrorMessage"] = "This book has already been returned.";
                    return View("AlreadyReturned");
                }

                borrowRecord.ReturnDate = DateTime.UtcNow;

                if (borrowRecord.Book != null)
                {
                    borrowRecord.Book.IsAvailable = true;
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Successfully returned '{borrowRecord.Book?.Title}'.";

                return RedirectToAction("Index", "Books");
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred while returning the book.";
                return View("Error");
            }
        }
    }
}