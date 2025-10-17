using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class CourseController : Controller
    {
        private readonly IConfiguration _config;

        public CourseController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            var courses = new List<Course>();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Courses", con);
            con.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courses.Add(new Course
                {
                    CourseId = (int)reader["CourseId"],
                    CourseName = reader["CourseName"].ToString(),
                    Duration = reader["Duration"].ToString()
                });
            }
            return View(courses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course model)
        {

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("INSERT INTO Courses (CourseName, Duration) VALUES (@CourseName, @Duration)", con);
            cmd.Parameters.AddWithValue("@CourseName", model.CourseName);
            cmd.Parameters.AddWithValue("@Duration", model.Duration);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Course course = new();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Courses WHERE CourseId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                course.CourseId = (int)reader["CourseId"];
                course.CourseName = reader["CourseName"].ToString();
                course.Duration = reader["Duration"].ToString();
            }
            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(Course model)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("UPDATE Courses SET CourseName=@CourseName, Duration=@Duration WHERE CourseId=@id", con);
            cmd.Parameters.AddWithValue("@CourseName", model.CourseName);
            cmd.Parameters.AddWithValue("@Duration", model.Duration);
            cmd.Parameters.AddWithValue("@id", model.CourseId);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("DELETE FROM Courses WHERE CourseId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }
    }
}