using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LMSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IConfiguration _config;

        public StudentController(IConfiguration config)
        {
            _config = config;
        }

        // ===================== INDEX =====================

        public IActionResult Index(string? searchTerm, int page = 1)
        {
            StudentIndexViewModel model = new StudentIndexViewModel();

            model.SearchTerm = searchTerm;
            model.CurrentPage = page < 1 ? 1 : page;

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            con.Open();

            string where = "";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                where =
                    " WHERE Student_Name LIKE @Search OR Email LIKE @Search OR Phone_Number LIKE @Search";
            }

            string countQuery =
                $"SELECT COUNT(*) FROM Students{where}";

            using (SqlCommand countCmd = new SqlCommand(countQuery, con))
            {
                if (!string.IsNullOrEmpty(searchTerm))
                    countCmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                int totalRecords = (int)countCmd.ExecuteScalar();

                model.TotalPages =
                    (int)Math.Ceiling((double)totalRecords / model.PageSize);
            }

            if (model.CurrentPage > model.TotalPages &&
                model.TotalPages > 0)
            {
                model.CurrentPage = model.TotalPages;
            }

            int offset =
                (model.CurrentPage - 1) * model.PageSize;

            string query = $@"
                    SELECT *
                    FROM Students
                    {where}
                    ORDER BY StudentId
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(searchTerm))
                    cmd.Parameters.AddWithValue("@Search",
                        "%" + searchTerm + "%");

                cmd.Parameters.AddWithValue("@Offset", offset);
                cmd.Parameters.AddWithValue("@PageSize",
                    model.PageSize);

                using SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    model.Students.Add(new StudentModel
                    {
                        StudentId =
                            Convert.ToInt32(reader["StudentId"]),

                        StudentName =
                            reader["Student_Name"].ToString(),

                        Email =
                            reader["Email"].ToString(),

                        Phone =
                            reader["Phone_Number"].ToString()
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
        public IActionResult Create(StudentModel student)
        {
            if (!ModelState.IsValid)
                return View(student);

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Students
                (Student_Name,Email,Phone_Number)
                VALUES
                (@Name,@Email,@Phone)", con);

            cmd.Parameters.AddWithValue("@Name",
                student.StudentName);

            cmd.Parameters.AddWithValue("@Email",
                student.Email);

            cmd.Parameters.AddWithValue("@Phone",
                student.Phone);

            con.Open();

            cmd.ExecuteNonQuery();

            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT =====================

        public IActionResult Edit(int id)
        {
            StudentModel student = new StudentModel();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Students WHERE StudentId=@Id",
                con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                student.StudentId =
                    Convert.ToInt32(reader["StudentId"]);

                student.StudentName =
                    reader["Student_Name"].ToString();

                student.Email =
                    reader["Email"].ToString();

                student.Phone =
                    reader["Phone_Number"].ToString();
            }

            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(StudentModel student)
        {
            if (!ModelState.IsValid)
                return View(student);

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                @"UPDATE Students
                  SET Student_Name=@Name,
                      Email=@Email,
                      Phone_Number=@Phone
                  WHERE StudentId=@Id", con);

            cmd.Parameters.AddWithValue("@Name", student.StudentName);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@Phone", student.Phone);
            cmd.Parameters.AddWithValue("@Id", student.StudentId);

            con.Open();

            cmd.ExecuteNonQuery();

            return RedirectToAction(nameof(Index));
        }

        // ===================== DELETE =====================

        // GET: Student/Delete/5
        public IActionResult Delete(int id)
        {
            StudentModel student = new StudentModel();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Students WHERE StudentId=@Id",
                con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                student.StudentId = Convert.ToInt32(reader["StudentId"]);
                student.StudentName = reader["Student_Name"].ToString();
                student.Email = reader["Email"].ToString();
                student.Phone = reader["Phone_Number"].ToString();
            }

            return View(student);
        }
        // POST: Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Students WHERE StudentId=@Id", con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            cmd.ExecuteNonQuery();

            return RedirectToAction(nameof(Index));
        }
    }
}