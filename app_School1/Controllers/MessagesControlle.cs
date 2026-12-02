using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly string _conStr;

        public MessagesController()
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
                List<Messages> list = new List<Messages>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Messages";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Messages m = new Messages()
                            {
                                Msg_id = (int)rdr["Msg_id"],
                                Msg_text = rdr["Msg_text"].ToString(),
                                from_user = (int)rdr["from_user"],
                                to_user = (int)rdr["to_user"],
                                Msg_type = (int)rdr["Msg_type"],
                                sent_date = Convert.ToDateTime(rdr["sent_date"])
                            };

                            list.Add(m);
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
        // ✅ ADD (مع التحقق من Users)
        // ===============================
        [HttpPost("Add")]
        public IActionResult Add(Messages m)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    

                    // ✅ إضافة الرسالة
                    string sql = @"INSERT INTO Messages
                                  (Msg_text, from_user, to_user, Msg_type, sent_date)
                                  VALUES
                                  (@Msg_text, @from_user, @to_user, @Msg_type, @sent_date)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Msg_text", m.Msg_text);
                        cmd.Parameters.AddWithValue("@from_user", m.from_user);
                        cmd.Parameters.AddWithValue("@to_user", m.to_user);
                        cmd.Parameters.AddWithValue("@Msg_type", m.Msg_type);
                        cmd.Parameters.AddWithValue("@sent_date", m.sent_date);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("تم إرسال الرسالة بنجاح");
                        else
                            return BadRequest("فشل إرسال الرسالة");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // ✅ DELETE
        // ===============================
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "DELETE FROM Messages WHERE Msg_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("تم الحذف");
                        else
                            return NotFound("غير موجود");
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