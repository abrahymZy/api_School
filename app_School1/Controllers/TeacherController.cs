using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Collections.Generic;
using app_School1.Models;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly string _constr;

        public TeacherController()
        {
            _constr = connectionstring.getConnection();
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetTeachers()
        {
            List<Table_teacher_table> teachers = new List<Table_teacher_table>();

            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM teachers", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    teachers.Add(new Table_teacher_table
                    {
                        Teach_id = (int)dr["Teach_id"],
                        Teach_name = dr["Teach_name"].ToString(),
                        image = dr["image"] as byte[],
                        state = (bool)dr["is_active"],
                        phone = dr["phone"].ToString()
                    });
                }
            }

            return Ok(teachers);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetTeacher(int id)
        {
            Table_teacher_table teacher = null;

            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM teachers WHERE Teach_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    teacher = new Table_teacher_table
                    {
                        Teach_id = (int)dr["Teach_id"],
                        Teach_name = dr["Teach_name"].ToString(),
                        image = dr["image"] as byte[],
                        state = (bool)dr["is_active"],
                        phone = dr["phone"].ToString()
                    };
                }
            }

            if (teacher == null)
                return NotFound("Teacher not found");

            return Ok(teacher);
        }

        // ✅ INSERT
        [HttpPost]
        public IActionResult AddTeacher([FromBody] Table_teacher_table t)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO teachers (Teach_name, image, is_active, phone) VALUES (@name, @image, @state, @phone)",
                    con);

                cmd.Parameters.AddWithValue("@name", t.Teach_name);
                cmd.Parameters.AddWithValue("@image", (object)t.image ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@state", t.state);
                cmd.Parameters.AddWithValue("@phone", t.phone);

                cmd.ExecuteNonQuery();
            }

            return Ok("Added successfully");
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateTeacher(int id, [FromBody] Table_teacher_table t)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE teachers SET Teach_name=@name, image=@image, is_active=@state, phone=@phone WHERE Teach_id=@id",
                    con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", t.Teach_name);
                cmd.Parameters.AddWithValue("@image", (object)t.image ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@state", t.state);
                cmd.Parameters.AddWithValue("@phone", t.phone);

                cmd.ExecuteNonQuery();
            }

            return Ok("Updated successfully");
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteTeacher(int id)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM teachers WHERE Teach_id=@id",
                    con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return Ok("Deleted successfully");
        }
    }
}