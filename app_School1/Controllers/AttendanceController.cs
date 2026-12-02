using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly string _conStr;

        public AttendanceController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // ✅ GET ALL
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<Attendance> list = new List<Attendance>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Attendance";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Attendance a = new Attendance()
                            {
                                Att_id = (int)rdr["Att_id"],
                                Stu_id = (int)rdr["Stu_id"],
                                isAttend = (bool)rdr["is_present"],
                                because = rdr["reason"] == DBNull.Value ? "" : rdr["reason"].ToString()
                            };

                            list.Add(a);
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
        // ✅ GET BY ID
        // ===============================
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Attendance WHERE Att_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                Attendance a = new Attendance()
                                {
                                    Att_id = (int)rdr["Att_id"],
                                    Stu_id = (int)rdr["Stu_id"],
                                    isAttend = (bool)rdr["is_present"],
                                    because = rdr["reason"] == DBNull.Value ? "" : rdr["reason"].ToString()
                                };

                                return Ok(a);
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
        // ➕ ADD
        // ===============================
        [HttpPost("Add")]
        public IActionResult Add(Attendance a)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Attendance
                                  (Stu_id, is_present, reason, att_date)
                                  VALUES
                                  (@Stu_id, @is_present, @reason, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Stu_id", a.Stu_id);
                        cmd.Parameters.AddWithValue("@is_present", a.isAttend);
                        cmd.Parameters.AddWithValue("@reason", (object)a.because ?? DBNull.Value);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Added successfully");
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
        // ❌ DELETE
        // ===============================
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "DELETE FROM Attendance WHERE Att_id=@id";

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
        // ✏️ UPDATE
        // ===============================
        [HttpPut("Update")]
        public IActionResult Update(Attendance a)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Attendance SET
                                  Stu_id=@Stu_id,
                                  is_present=@is_present,
                                  reason=@reason
                                  WHERE Att_id=@Att_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Att_id", a.Att_id);
                        cmd.Parameters.AddWithValue("@Stu_id", a.Stu_id);
                        cmd.Parameters.AddWithValue("@is_present", a.isAttend);
                        cmd.Parameters.AddWithValue("@reason", (object)a.because ?? DBNull.Value);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Updated successfully");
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