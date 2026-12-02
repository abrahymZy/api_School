using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeworkController : ControllerBase
    {
        private readonly string _conStr;

        public HomeworkController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // ✅ 1. عرض كل البيانات
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<Homework> list = new List<Homework>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Homework";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Homework hw = new Homework()
                            {
                                Hw_id = (int)rdr["Hw_id"],
                                Class_id = (int)rdr["Class_id"],
                                Lec_id = (int)rdr["Lec_id"],
                                Homework_text = (string)rdr["Homework_text"],
                                day = (string)rdr["day"],
                                date = Convert.ToDateTime(rdr["hw_date"]).ToString()
                            };

                            list.Add(hw);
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
        // ✅ 2. البحث بالـ ID
        // ===============================
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Homework WHERE Hw_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                Homework hw = new Homework()
                                {
                                    Hw_id = (int)rdr["Hw_id"],
                                    Class_id = (int)rdr["Class_id"],
                                    Lec_id = (int)rdr["Lec_id"],
                                    Homework_text = rdr["Homework_text"].ToString(),
                                    day =(string)rdr["day"],
                                    date = Convert.ToDateTime(rdr["hw_date"]).ToString()
                                };

                                return Ok(hw);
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
        // ✅ 3. إضافة
        // ===============================
        [HttpPost("Add")]
        public IActionResult Add(Homework hw)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Homework
                                   (Class_id, Lec_id, Homework_text, day, hw_date)
                                   VALUES
                                   (@Class_id, @Lec_id, @Homework_text, @day, @hw_date)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Class_id", hw.Class_id);
                        cmd.Parameters.AddWithValue("@Lec_id", hw.Lec_id);
                        cmd.Parameters.AddWithValue("@Homework_text", hw.Homework_text);
                        cmd.Parameters.AddWithValue("@day", hw.day);
                        cmd.Parameters.AddWithValue("@hw_date", hw.date);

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
        // ✅ 4. حذف
        // ===============================
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "DELETE FROM Homework WHERE Hw_id=@id";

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
        // ✅ 5. تعديل
        // ===============================
        [HttpPut("Update")]
        public IActionResult Update(Homework hw)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Homework SET
                                   Class_id=@Class_id,
                                   Lec_id=@Lec_id,
                                   Homework_text=@Homework_text,
                                   day=@day,
                                   hw_date=@hw_date
                                   WHERE Hw_id=@Hw_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Hw_id", hw.Hw_id);
                        cmd.Parameters.AddWithValue("@Class_id", hw.Class_id);
                        cmd.Parameters.AddWithValue("@Lec_id", hw.Lec_id);
                        cmd.Parameters.AddWithValue("@Homework_text", hw.Homework_text);
                        cmd.Parameters.AddWithValue("@day", hw.day);
                        cmd.Parameters.AddWithValue("@hw_date", hw.date);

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