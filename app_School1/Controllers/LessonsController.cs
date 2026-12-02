using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly string _conStr;

        public LessonsController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // ✅ عرض كل الدروس
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<Lessons> list = new List<Lessons>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Lessons";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Lessons l = new Lessons()
                            {
                                Less_id = (int)rdr["Less_id"],
                                Lec_id = (int)rdr["Lec_id"],
                                Lesson_title = rdr["Lesson_title"].ToString(),
                                day = rdr["day"].ToString(),
                                lesson_date = Convert.ToDateTime(rdr["lesson_date"]),
                                lesson_file = rdr["lesson_file"] == DBNull.Value
                                    ? null
                                    : (byte[])rdr["lesson_file"]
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
        // ✅ البحث بالـ ID
        // ===============================
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Lessons WHERE Less_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                Lessons l = new Lessons()
                                {
                                    Less_id = (int)rdr["Less_id"],
                                    Lec_id = (int)rdr["Lec_id"],
                                    Lesson_title = rdr["Lesson_title"].ToString(),
                                    day = rdr["day"].ToString(),
                                    lesson_date = Convert.ToDateTime(rdr["lesson_date"]),

                                    lesson_file = rdr["lesson_file"] == DBNull.Value
                                        ? null
                                        : (byte[])rdr["lesson_file"]
                                };

                                return Ok(l);
                            }
                            else
                            {
                                return NotFound("No Data Found");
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
        // ✅ إضافة درس
        // ===============================
        [HttpPost("Add")]
        public IActionResult Add(Lessons l)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Lessons
                                  ( Lec_id, Lesson_title, lesson_file, lesson_date, day)
                                  VALUES
                                  (@Lec_id, @Lesson_title, @lesson_file, @lesson_date, @day)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                       
                        cmd.Parameters.AddWithValue("@Lec_id", l.Lec_id);
                        cmd.Parameters.AddWithValue("@Lesson_title", l.Lesson_title);
                        cmd.Parameters.AddWithValue("@lesson_file", (object)l.lesson_file ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@lesson_date", l.lesson_date);
                        cmd.Parameters.AddWithValue("@day", l.day);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("تمت الإضافة بنجاح");
                        else
                            return BadRequest("فشل في الإضافة");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // ✅ حذف
        // ===============================
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "DELETE FROM Lessons WHERE Less_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("تم الحذف بنجاح");
                        else
                            return NotFound("العنصر غير موجود");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // ✅ تعديل
        // ===============================
        [HttpPut("Update")]
        public IActionResult Update(Lessons l)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Lessons SET
                                   Lec_id=@Lec_id,
                                   Lesson_title=@Lesson_title,
                                   lesson_file=@lesson_file,
                                   lesson_date=@lesson_date,
                                   day=@day
                                   WHERE Less_id=@Less_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Less_id", l.Less_id);
                        cmd.Parameters.AddWithValue("@Lec_id", l.Lec_id);
                        cmd.Parameters.AddWithValue("@Lesson_title", l.Lesson_title);
                        cmd.Parameters.AddWithValue("@lesson_file", (object)l.lesson_file ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@lesson_date", l.lesson_date);
                        cmd.Parameters.AddWithValue("@day", l.day);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("تم التعديل بنجاح");
                        else
                            return NotFound("العنصر غير موجود");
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