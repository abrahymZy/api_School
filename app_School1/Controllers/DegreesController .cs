using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DegreesController : ControllerBase
    {
        private readonly string _conStr;

        public DegreesController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // ✅ 1. عرض كل الدرجات
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<Degrees> list = new List<Degrees>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Grades";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Degrees d = new Degrees()
                            {
                                Deg_id = (int)rdr["Deg_id"],
                                Stu_id = (int)rdr["Stu_id"],
                                Sub_id = (int)rdr["Sub_id"],
                                Class_id = (int)rdr["Class_id"],
                                month = Convert.ToDateTime(rdr["month"]),

                                Homework_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Homework_deg"] ?? -1),
                                Answer_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Answer_deg"] ?? -1),
                                Exam_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Exam_deg"] ?? -1),
                                Attend_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Attend_deg"] ?? -1),

                                total = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["total"] ?? -1),
                                part = (int)rdr["part"],
                                endPart = Convert.ToDecimal((rdr["endPart"] == DBNull.Value)? -1 : rdr["endPart"])
                            };

                            list.Add(d);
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

                    string sql = "SELECT * FROM Grades WHERE Deg_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                Degrees d = new Degrees()
                                {
                                    Deg_id = (int)rdr["Deg_id"],
                                    Stu_id = (int)rdr["Stu_id"],
                                    Sub_id = (int)rdr["Sub_id"],
                                    Class_id = (int)rdr["Class_id"],
                                    month = Convert.ToDateTime(rdr["month"]),

                                    Homework_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Homework_deg"] ?? -1),
                                    Answer_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Answer_deg"] ?? -1),
                                    Exam_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Exam_deg"] ?? -1),
                                    Attend_deg = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["Attend_deg"] ?? -1),

                                    total = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["total"] ?? -1),
                                    part = (int)rdr["part"],
                                    endPart = Convert.ToDecimal((rdr["endPart"] == DBNull.Value) ? -1 : rdr["endPart"])
                                };

                                return Ok(d);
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
        public IActionResult Add(Degrees d)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Grades
                                  (Stu_id, Sub_id, Class_id, month,
                                   Homework_deg, Answer_deg, Exam_deg, Attend_deg,
                                   part, endPart)
                                  VALUES
                                  (@Stu_id, @Sub_id, @Class_id, @month,
                                   @Homework_deg, @Answer_deg, @Exam_deg, @Attend_deg,
                                   @part, @endPart)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Stu_id", d.Stu_id);
                        cmd.Parameters.AddWithValue("@Sub_id", d.Sub_id);
                        cmd.Parameters.AddWithValue("@Class_id", d.Class_id);
                        cmd.Parameters.AddWithValue("@month", d.month);

                        cmd.Parameters.AddWithValue("@Homework_deg", d.Homework_deg);
                        cmd.Parameters.AddWithValue("@Answer_deg", d.Answer_deg);
                        cmd.Parameters.AddWithValue("@Exam_deg", d.Exam_deg);
                        cmd.Parameters.AddWithValue("@Attend_deg", d.Attend_deg);

                        cmd.Parameters.AddWithValue("@part", d.part);
                        cmd.Parameters.AddWithValue("@endPart", d.endPart);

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

                    string sql = "DELETE FROM Grades WHERE Deg_id=@id";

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
        public IActionResult Update(Degrees d)
        {
            try
            {
               
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Grades SET
                                   Stu_id=@Stu_id,
                                   Sub_id=@Sub_id,
                                   Class_id=@Class_id,
                                   month=@month,
                                   Homework_deg=@Homework_deg,
                                   Answer_deg=@Answer_deg,
                                   Exam_deg=@Exam_deg,
                                   Attend_deg=@Attend_deg,
                                   part=@part,
                                   endPart=@endPart
                                   WHERE Deg_id=@Deg_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Deg_id", d.Deg_id);
                        cmd.Parameters.AddWithValue("@Stu_id", d.Stu_id);
                        cmd.Parameters.AddWithValue("@Sub_id", d.Sub_id);
                        cmd.Parameters.AddWithValue("@Class_id", d.Class_id);
                        cmd.Parameters.AddWithValue("@month", d.month);

                        cmd.Parameters.AddWithValue("@Homework_deg", d.Homework_deg);
                        cmd.Parameters.AddWithValue("@Answer_deg", d.Answer_deg);
                        cmd.Parameters.AddWithValue("@Exam_deg", d.Exam_deg);
                        cmd.Parameters.AddWithValue("@Attend_deg", d.Attend_deg);

                        cmd.Parameters.AddWithValue("@part", d.part);
                        cmd.Parameters.AddWithValue("@endPart", d.endPart);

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