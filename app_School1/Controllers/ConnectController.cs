using app_School1.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data.SqlClient;

namespace app_School1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConnectController : ControllerBase
    {
        private readonly string _conStr;

        public ConnectController()
        {
            _conStr = connectionstring.getConnection();
        }

        [HttpGet("ConnectToDB")]
        public IActionResult Get()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_conStr))
                {
                    con.Open();

                    if (con.State == System.Data.ConnectionState.Open)
                        return Ok("متصل");
                    else
                        return NotFound("غير متصل");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "خطأ: " + ex.Message);
            }
        }
    }
}