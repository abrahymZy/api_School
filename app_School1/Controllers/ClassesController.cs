using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly string _conStr;

        public ClassesController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // ✅ 1. عرض كل الصفوف
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<Classes> list = new List<Classes>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Classes";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Classes cls = new Classes()
                            {
                                Class_id = (int)rdr["Class_id"],
                                Class_name = rdr["Class_name"].ToString(),
                                Group_name = rdr["Group_name"].ToString()
                            };

                            list.Add(cls);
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

                    string sql = "SELECT * FROM Classes WHERE Class_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                Classes cls = new Classes()
                                {
                                    Class_id = (int)rdr["Class_id"],
                                    Class_name = rdr["Class_name"].ToString(),
                                    Group_name = rdr["Group_name"].ToString()
                                };

                                return Ok(cls);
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
        public IActionResult Add(Classes cls)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Classes (Class_name, Group_name)
                                   VALUES (@Class_name, @Group_name)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Class_name", cls.Class_name);
                        cmd.Parameters.AddWithValue("@Group_name", cls.Group_name);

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

                    string sql = "DELETE FROM Classes WHERE Class_id=@id";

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
        public IActionResult Update(Classes cls)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Classes SET
                                   Class_name=@Class_name,
                                   Group_name=@Group_name
                                   WHERE Class_id=@Class_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Class_id", cls.Class_id);
                        cmd.Parameters.AddWithValue("@Class_name", cls.Class_name);
                        cmd.Parameters.AddWithValue("@Group_name", cls.Group_name);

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