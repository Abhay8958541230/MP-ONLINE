using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LMSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IConfiguration _configuration;

        public DashboardController(LibraryContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            DashboardModel dashboard = new DashboardModel();

            // Books (Entity Framework)
            dashboard.TotalBooks = _context.Books12.Count();

            // Active Borrowings (Entity Framework)
            dashboard.TotalBorrowings =
                _context.BorrowRecords12.Count(b => b.ReturnDate == null);

            using SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            con.Open();

            // Students
            SqlCommand studentCmd =
                new SqlCommand("SELECT COUNT(*) FROM Students", con);

            dashboard.TotalStudents =
                (int)studentCmd.ExecuteScalar();

            // Librarians
            SqlCommand librarianCmd =
                new SqlCommand("SELECT COUNT(*) FROM Librarians", con);

            dashboard.TotalLibrarians =
                (int)librarianCmd.ExecuteScalar();

            // Publications
            SqlCommand publicationCmd =
                new SqlCommand("SELECT COUNT(*) FROM Publications", con);

            dashboard.TotalPublications =
                (int)publicationCmd.ExecuteScalar();

            return View(dashboard);
        }
    }
}