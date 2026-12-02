using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Collections.Generic;
using app_School1.Models;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly string _constr;

        public SubjectController()
        {
            _constr = connectionstring.getConnection();
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetSubjects()
        {
            List<Table_Subject_table> subjects = new List<Table_Subject_table>();

            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Subjects", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    subjects.Add(new Table_Subject_table
                    {
                        Sub_id = (int)dr["Sub_id"],
                        Sub_name = dr["Sub_name"].ToString(),
                        Class_id = (int)dr["Class_id"]
                    });
                }
            }

            return Ok(subjects);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetSubject(int id)
        {
            Table_Subject_table subject = null;

            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Subjects WHERE Sub_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    subject = new Table_Subject_table
                    {
                        Sub_id = (int)dr["Sub_id"],
                        Sub_name = dr["Sub_name"].ToString(),
                        Class_id = (int)dr["Class_id"]
                    };
                }
            }

            if (subject == null)
                return NotFound("Subject not found");

            return Ok(subject);
        }

        // ✅ INSERT
        [HttpPost]
        public IActionResult AddSubject([FromBody] Table_Subject_table s)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Subjects (Sub_name, Class_id) VALUES (@name, @class)",
                    con);

                cmd.Parameters.AddWithValue("@name", s.Sub_name);
                cmd.Parameters.AddWithValue("@class", s.Class_id);

                cmd.ExecuteNonQuery();
            }

            return Ok("Added successfully");
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateSubject(int id, [FromBody] Table_Subject_table s)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Subjects SET Sub_name=@name, Class_id=@class WHERE Sub_id=@id",
                    con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", s.Sub_name);
                cmd.Parameters.AddWithValue("@class", s.Class_id);

                cmd.ExecuteNonQuery();
            }

            return Ok("Updated successfully");
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteSubject(int id)
        {
            using (SqlConnection con = new SqlConnection(_constr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Subjects WHERE Sub_id=@id",
                    con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return Ok("Deleted successfully");
        }
    }
}