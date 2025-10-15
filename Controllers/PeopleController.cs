using Azure.Core;
using BiodataTestAdaya.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace BiodataTestAdaya.Controllers
{
    public class PeopleController : Controller
    {
        private readonly IConfiguration _config;

        public PeopleController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitData([FromBody] SubmitModel request)
        {
            var people = request.Payload;

            for (int i = 99; i < people.Count; i += 100)
            {
                if (!people[i].HobbyName.Equals("Tidur", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest($"Terdapat error pada baris {people[i].Id} tidak menyukai hobi tidur");
                }
            }

            try
            {
                using (var conn = new Microsoft.Data.SqlClient.SqlConnection(_config.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();

                    var dt = new DataTable();
                    dt.Columns.Add("Name", typeof(string));
                    dt.Columns.Add("GenderId", typeof(int));
                    dt.Columns.Add("HobbyName", typeof(string));
                    dt.Columns.Add("Age", typeof(int));

                    foreach (var p in people)
                    {
                        dt.Rows.Add(p.Name, p.GenderId, p.HobbyName, p.Age);
                    }

                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("dbo.InsertPeopleData", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        var param = cmd.Parameters.AddWithValue("@PeopleData", dt);
                        param.SqlDbType = SqlDbType.Structured;
                        param.TypeName = "dbo.PersonTableType";

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                return Json(new
                {
                    success = true,
                    message = $"Data dari {request.Name} {request.Age} ({request.Email}) berhasil disimpan ke database!"
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Terjadi error: {ex.Message}");
            }
        }
    }
}
