using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LectureController : ControllerBase
    {
        private readonly string _conStr;

        public LectureController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // GET ALL
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<Lecture> list = new List<Lecture>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Lectures";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Lecture l = new Lecture()
                            {
                                Lec_id = (int)rdr["Lec_id"],
                                Sub_id = (int)rdr["Sub_id"],
                                Class_id = (int)rdr["Class_id"],
                                Teach_id = (int)rdr["Teach_id"]
                            };

                            list.Add(l);
                        }
                    }
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // GET BY ID
        // ===============================
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Lectures WHERE Lec_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                Lecture l = new Lecture()
                                {
                                    Lec_id = (int)rdr["Lec_id"],
                                    Sub_id = (int)rdr["Sub_id"],
                                    Class_id = (int)rdr["Class_id"],
                                    Teach_id = (int)rdr["Teach_id"]
                                };

                                return Ok(l);
                            }
                            else
                            {
                                return NotFound("Not found");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // ADD
        // ===============================
        [HttpPost("Add")]
        public IActionResult Add(Lecture l)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Lectures
                                  (Sub_id, Teach_id, Class_id)
                                  VALUES
                                  (@Sub_id, @Teach_id, @Class_id)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Sub_id", l.Sub_id);
                        cmd.Parameters.AddWithValue("@Teach_id", l.Teach_id);
                        cmd.Parameters.AddWithValue("@Class_id", l.Class_id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Lecture added successfully");
                        else
                            return BadRequest("Insert failed");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // DELETE
        // ===============================
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "DELETE FROM Lectures WHERE Lec_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Deleted");
                        else
                            return NotFound("Not found");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // UPDATE
        // ===============================
        [HttpPut("Update")]
        public IActionResult Update(Lecture l)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Lectures SET
                                  Sub_id=@Sub_id,
                                  Teach_id=@Teach_id,
                                  Class_id=@Class_id
                                  WHERE Lec_id=@Lec_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Lec_id", l.Lec_id);
                        cmd.Parameters.AddWithValue("@Sub_id", l.Sub_id);
                        cmd.Parameters.AddWithValue("@Teach_id", l.Teach_id);
                        cmd.Parameters.AddWithValue("@Class_id", l.Class_id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Updated");
                        else
                            return NotFound("Not found");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}