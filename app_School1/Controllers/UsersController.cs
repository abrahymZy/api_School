using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly string _conStr;

        public UsersController()
        {
            _conStr = connectionstring.getConnection();
        }

        // ===============================
        // ✅ GET ALL USERS
        // ===============================
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                List<User> list = new List<User>();

                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "SELECT * FROM Users";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            User u = new User()
                            {
                                User_id = (int)rdr["User_id"],
                                User_name = rdr["User_name"].ToString(),
                                state = (bool)rdr["is_active"],
                                password = rdr["password_hash"].ToString()
                            };

                            list.Add(u);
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

                    string sql = "SELECT * FROM Users WHERE User_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                User u = new User()
                                {
                                    User_id = (int)rdr["User_id"],
                                    User_name = rdr["User_name"].ToString(),
                                    state = (bool)rdr["is_active"],
                                    password = rdr["password_hash"].ToString()
                                };

                                return Ok(u);
                            }
                            else
                            {
                                return NotFound("User not found");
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
        // ✅ ADD USER
        // ===============================
        [HttpPost("Add")]
        public IActionResult Add(User u)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"INSERT INTO Users
                                  (User_name, password_hash, is_active)
                                  VALUES
                                  (@User_name, @password, @state)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@User_name", u.User_name);
                        cmd.Parameters.AddWithValue("@password", u.password);
                        cmd.Parameters.AddWithValue("@state", u.state);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("User created successfully");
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
        // ❌ DELETE USER
        // ===============================
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = "DELETE FROM Users WHERE User_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Deleted successfully");
                        else
                            return NotFound("User not found");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ===============================
        // ✏️ UPDATE USER
        // ===============================
        [HttpPut("Update")]
        public IActionResult Update(User u)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    string sql = @"UPDATE Users SET
                                  User_name=@User_name,
                                  password_hash=@password,
                                  is_active=@state
                                  WHERE User_id=@User_id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@User_id", u.User_id);
                        cmd.Parameters.AddWithValue("@User_name", u.User_name);
                        cmd.Parameters.AddWithValue("@password", u.password);
                        cmd.Parameters.AddWithValue("@state", u.state);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            return Ok("Updated successfully");
                        else
                            return NotFound("User not found");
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