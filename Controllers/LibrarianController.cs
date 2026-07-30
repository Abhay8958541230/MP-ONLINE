using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LMSystem.Controllers
{
    public class LibrarianController : Controller
    {
        private readonly IConfiguration _config;

        public LibrarianController(IConfiguration config)
        {
            _config = config;
        }

        // ===================== INDEX =====================
        public IActionResult Index(string? searchTerm, int page = 1)
        {
            var model = new LibrarianIndexViewModel
            {
                SearchTerm = searchTerm,
                CurrentPage = page < 1 ? 1 : page
            };

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            con.Open();

            string where = "";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                where = " WHERE Librarian_Name LIKE @Search OR Phone_Number LIKE @Search";
            }

            string countQuery = $"SELECT COUNT(*) FROM Librarians{where}";

            using (SqlCommand countCmd = new SqlCommand(countQuery, con))
            {
                if (!string.IsNullOrEmpty(searchTerm))
                    countCmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");

                int totalRecords = (int)countCmd.ExecuteScalar();

                model.TotalPages = (int)Math.Ceiling((double)totalRecords / model.PageSize);
            }

            if (model.CurrentPage > model.TotalPages && model.TotalPages > 0)
                model.CurrentPage = model.TotalPages;

            int offset = (model.CurrentPage - 1) * model.PageSize;

            string dataQuery = $@"
                SELECT *
                FROM Librarians
                {where}
                ORDER BY LibrarianId
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            using (SqlCommand cmd = new SqlCommand(dataQuery, con))
            {
                if (!string.IsNullOrEmpty(searchTerm))
                    cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");

                cmd.Parameters.AddWithValue("@Offset", offset);
                cmd.Parameters.AddWithValue("@PageSize", model.PageSize);

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    model.Librarians.Add(new LibrarianModel
                    {
                        LibrarianId = Convert.ToInt32(reader["LibrarianId"]),
                        Name = reader["Librarian_Name"].ToString(),
                        Age = Convert.ToInt32(reader["Age"]),
                        Phone = reader["Phone_Number"].ToString()
                    });
                }
            }

            return View(model);
        }

        // ===================== CREATE =====================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(LibrarianModel librarian)
        {
            if (!ModelState.IsValid)
                return View(librarian);

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Librarians
                (Librarian_Name,Age,Phone_Number)
                VALUES
                (@Name,@Age,@Phone)", con);

            cmd.Parameters.AddWithValue("@Name", librarian.Name);
            cmd.Parameters.AddWithValue("@Age", librarian.Age);
            cmd.Parameters.AddWithValue("@Phone", librarian.Phone);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        // ===================== EDIT =====================

        public IActionResult Edit(int id)
        {
            LibrarianModel librarian = new LibrarianModel();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Librarians WHERE LibrarianId=@Id", con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                librarian.LibrarianId = Convert.ToInt32(reader["LibrarianId"]);
                librarian.Name = reader["Librarian_Name"].ToString();
                librarian.Age = Convert.ToInt32(reader["Age"]);
                librarian.Phone = reader["Phone_Number"].ToString();
            }

            return View(librarian);
        }
        [HttpPost]
        public IActionResult Edit(LibrarianModel librarian)
        {
            if (!ModelState.IsValid)
                return View(librarian);

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                @"UPDATE Librarians
                  SET Librarian_Name=@Name,
                      Age=@Age,
                      Phone_Number=@Phone
                  WHERE LibrarianId=@Id", con);

            cmd.Parameters.AddWithValue("@Name", librarian.Name);
            cmd.Parameters.AddWithValue("@Age", librarian.Age);
            cmd.Parameters.AddWithValue("@Phone", librarian.Phone);
            cmd.Parameters.AddWithValue("@Id", librarian.LibrarianId);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        // ===================== DELETE =====================

        // GET: Librarian/Delete/5
        public IActionResult Delete(int id)
        {
            LibrarianModel librarian = new LibrarianModel();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Librarians WHERE LibrarianId=@Id", con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                librarian.LibrarianId = Convert.ToInt32(reader["LibrarianId"]);
                librarian.Name = reader["Librarian_Name"].ToString();
                librarian.Age = Convert.ToInt32(reader["Age"]);
                librarian.Phone = reader["Phone_Number"].ToString();
            }

            return View(librarian);
        }

        // POST: Librarian/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Librarians WHERE LibrarianId=@Id", con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction(nameof(Index));
        }
    }
}