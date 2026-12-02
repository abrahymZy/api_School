using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Collections.Generic;
using app_School1.Models;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly string _constr;

        public StudentController()
        {
            _constr = connectionstring.getConnection();
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetStudents()
        {
            List<Table_student_table> students = new List<Table_student_table>();

            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM students", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    students.Add(new Table_student_table
                    {
                        Stu_id = (int)dr["Stu_id"],
                        Stu_name = dr["Stu_name"].ToString(),
                        Class_id = (int)dr["Class_id"],
                        phone = dr["phone"].ToString(),
                        image = dr["image"] as byte[],
                        state = (bool)dr["is_active"],
                        address = dr["address"].ToString()
                    });
                }
            }

            return Ok(students);
        }

        // ✅ INSERT
        [HttpPost]
        public IActionResult AddStudent([FromBody] Table_student_table s)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO sTUDENTS (Stu_name, Class_id, phone, image, IS_ACTIVE, address) " +
                    "VALUES (@name, @class, @phone, @image, @state, @address)", con);

                cmd.Parameters.AddWithValue("@name", s.Stu_name);
                cmd.Parameters.AddWithValue("@class", s.Class_id);
                cmd.Parameters.AddWithValue("@phone", s.phone);
                cmd.Parameters.AddWithValue("@image", (object)s.image ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@state", s.state);
                cmd.Parameters.AddWithValue("@address", s.address);

                cmd.ExecuteNonQuery();
            }

            return Ok("Added successfully");
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Table_student_table s)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE students SET Stu_name=@name, Class_id=@class, phone=@phone, image=@image, is_active=@state, address=@address WHERE Stu_id=@id",
                    con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", s.Stu_name);
                cmd.Parameters.AddWithValue("@class", s.Class_id);
                cmd.Parameters.AddWithValue("@phone", s.phone);
                cmd.Parameters.AddWithValue("@image", (object)s.image ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@state", s.state);
                cmd.Parameters.AddWithValue("@address", s.address);

                cmd.ExecuteNonQuery();
            }

            return Ok("Updated successfully");
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM students WHERE Stu_id=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return Ok("Deleted successfully");
        }
    }
}