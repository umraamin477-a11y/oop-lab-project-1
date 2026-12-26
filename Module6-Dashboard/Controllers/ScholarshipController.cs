using FINTECHIMPACTDASHBOARD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FINTECHIMPACTDASHBOARD.Controllers
{
    public class ScholarshipController : Controller
    {
        private readonly IConfiguration _configuration;

        public ScholarshipController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString("DefaultConnection")!;

        // DISPLAY AND FILTER SCHOLARSHIPS
        [HttpGet]
        public IActionResult Index(
            string? search,
            string? field,
            decimal? minAmount,
            DateTime? deadlineBefore)
        {
            var scholarships = new List<Scholarship>();

            using SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string query = @"
                SELECT ScholarshipId, Title, Description, Field,
                       Amount, Seats, MinCgpa, Deadline, CreatedBy, IsActive
                FROM dbo.Module3Scholarships
                WHERE (@Search IS NULL OR Title LIKE '%' + @Search + '%')
                AND (@Field IS NULL OR Field LIKE '%' + @Field + '%')
                AND (@MinAmount IS NULL OR Amount >= @MinAmount)
                AND (@Deadline IS NULL OR Deadline <= @Deadline)
                ORDER BY ScholarshipId DESC";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value =
                string.IsNullOrWhiteSpace(search)
                ? DBNull.Value : search.Trim();

            cmd.Parameters.Add("@Field", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(field)
                ? DBNull.Value : field.Trim();

            cmd.Parameters.Add("@MinAmount", SqlDbType.Decimal).Value =
                (object?)minAmount ?? DBNull.Value;

            cmd.Parameters.Add("@Deadline", SqlDbType.Date).Value =
                (object?)deadlineBefore?.Date ?? DBNull.Value;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                scholarships.Add(new Scholarship
                {
                    ScholarshipId = Convert.ToInt32(reader["ScholarshipId"]),
                    Title = Convert.ToString(reader["Title"]) ?? "",
                    Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? null : reader["Description"].ToString(),
                    Field = Convert.ToString(reader["Field"]) ?? "",
                    Amount = Convert.ToDecimal(reader["Amount"]),
                    Seats = Convert.ToInt32(reader["Seats"]),
                    MinCgpa = Convert.ToDecimal(reader["MinCgpa"]),
                    Deadline = Convert.ToDateTime(reader["Deadline"]),
                    CreatedBy = Convert.ToString(reader["CreatedBy"]) ?? "",
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }

            return View(scholarships);
        }

        // OPEN CREATE PAGE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // SAVE NEW SCHOLARSHIP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Scholarship s)
        {
            if (!ModelState.IsValid)
                return View(s);

            using SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string query = @"
                INSERT INTO dbo.Module3Scholarships
                (Title, Description, Field, Amount, Seats,
                 MinCgpa, Deadline, CreatedBy, IsActive)
                VALUES
                (@Title, @Description, @Field, @Amount, @Seats,
                 @MinCgpa, @Deadline, 'Admin', 1)";

            using SqlCommand cmd = new SqlCommand(query, con);

            AddScholarshipParameters(cmd, s);
            cmd.ExecuteNonQuery();

            TempData["Message"] = "Scholarship added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // OPEN EDIT PAGE
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Scholarship? s = null;

            using SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string query = @"
                SELECT * FROM dbo.Module3Scholarships
                WHERE ScholarshipId = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                s = new Scholarship
                {
                    ScholarshipId = Convert.ToInt32(reader["ScholarshipId"]),
                    Title = Convert.ToString(reader["Title"]) ?? "",
                    Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? null : reader["Description"].ToString(),
                    Field = Convert.ToString(reader["Field"]) ?? "",
                    Amount = Convert.ToDecimal(reader["Amount"]),
                    Seats = Convert.ToInt32(reader["Seats"]),
                    MinCgpa = Convert.ToDecimal(reader["MinCgpa"]),
                    Deadline = Convert.ToDateTime(reader["Deadline"]),
                    CreatedBy = Convert.ToString(reader["CreatedBy"]) ?? "",
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }

            if (s == null)
                return NotFound();

            return View(s);
        }

        // UPDATE SCHOLARSHIP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Scholarship s)
        {
            if (!ModelState.IsValid)
                return View(s);

            using SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string query = @"
                UPDATE dbo.Module3Scholarships
                SET Title = @Title,
                    Description = @Description,
                    Field = @Field,
                    Amount = @Amount,
                    Seats = @Seats,
                    MinCgpa = @MinCgpa,
                    Deadline = @Deadline
                WHERE ScholarshipId = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);

            AddScholarshipParameters(cmd, s);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = s.ScholarshipId;

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
                return NotFound();

            TempData["Message"] = "Scholarship updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE SCHOLARSHIP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            using SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string query = @"
                DELETE FROM dbo.Module3Scholarships
                WHERE ScholarshipId = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            int rows = cmd.ExecuteNonQuery();

            TempData["Message"] = rows > 0
                ? "Scholarship deleted successfully."
                : "Scholarship record was not found.";

            return RedirectToAction(nameof(Index));
        }

        // ACTIVATE OR DEACTIVATE SCHOLARSHIP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Toggle(int id)
        {
            using SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string query = @"
                UPDATE dbo.Module3Scholarships
                SET IsActive =
                    CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                WHERE ScholarshipId = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            int rows = cmd.ExecuteNonQuery();

            TempData["Message"] = rows > 0
                ? "Scholarship status updated successfully."
                : "Scholarship record was not found.";

            return RedirectToAction(nameof(Index));
        }

        // COMMON SQL PARAMETERS
        private static void AddScholarshipParameters(
            SqlCommand cmd, Scholarship s)
        {
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value =
                s.Title;

            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value =
                (object?)s.Description ?? DBNull.Value;

            cmd.Parameters.Add("@Field", SqlDbType.NVarChar, 100).Value =
                s.Field;

            cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value =
                s.Amount;

            cmd.Parameters.Add("@Seats", SqlDbType.Int).Value =
                s.Seats;

            cmd.Parameters.Add("@MinCgpa", SqlDbType.Decimal).Value =
                s.MinCgpa;

            cmd.Parameters.Add("@Deadline", SqlDbType.Date).Value =
                s.Deadline.Date;
        }
    }
}