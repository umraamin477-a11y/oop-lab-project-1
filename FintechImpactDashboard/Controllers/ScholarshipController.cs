using FINTECHIMPACTDASHBOARD.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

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

        [HttpGet]
        public IActionResult Index(
            string? search,
            string? field,
            decimal? minAmount,
            DateTime? deadlineBefore)
        {
            var scholarships = new List<Scholarship>();

            using MySqlConnection con = new MySqlConnection(ConnectionString);
            con.Open();

            string query = @"
                SELECT ScholarshipId, Title, Description, Field,
                       Amount, Seats, MinCgpa, Deadline, CreatedBy, IsActive
                FROM Module3Scholarships
                WHERE (@Search IS NULL OR Title LIKE CONCAT('%', @Search, '%'))
                AND (@Field IS NULL OR Field LIKE CONCAT('%', @Field, '%'))
                AND (@MinAmount IS NULL OR Amount >= @MinAmount)
                AND (@Deadline IS NULL OR Deadline <= @Deadline)
                ORDER BY ScholarshipId DESC";

            using MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.Add("@Search", MySqlDbType.VarChar, 200).Value =
                string.IsNullOrWhiteSpace(search)
                ? DBNull.Value : search.Trim();

            cmd.Parameters.Add("@Field", MySqlDbType.VarChar, 100).Value =
                string.IsNullOrWhiteSpace(field)
                ? DBNull.Value : field.Trim();

            cmd.Parameters.Add("@MinAmount", MySqlDbType.Decimal).Value =
                (object?)minAmount ?? DBNull.Value;

            cmd.Parameters.Add("@Deadline", MySqlDbType.Date).Value =
                (object?)deadlineBefore?.Date ?? DBNull.Value;

            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                scholarships.Add(ReadScholarship(reader));
            }

            return View(scholarships);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Scholarship s)
        {
            if (!ModelState.IsValid)
                return View(s);

            using MySqlConnection con = new MySqlConnection(ConnectionString);
            con.Open();

            string query = @"
                INSERT INTO Module3Scholarships
                (Title, Description, Field, Amount, Seats,
                 MinCgpa, Deadline, CreatedBy, IsActive)
                VALUES
                (@Title, @Description, @Field, @Amount, @Seats,
                 @MinCgpa, @Deadline, 'Admin', 1)";

            using MySqlCommand cmd = new MySqlCommand(query, con);
            AddScholarshipParameters(cmd, s);
            cmd.ExecuteNonQuery();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            using MySqlConnection con = new MySqlConnection(ConnectionString);
            con.Open();

            string query = @"
                SELECT * FROM Module3Scholarships
                WHERE ScholarshipId = @Id";

            using MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;

            using MySqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return NotFound();

            return View(ReadScholarship(reader));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Scholarship s)
        {
            if (!ModelState.IsValid)
                return View(s);

            using MySqlConnection con = new MySqlConnection(ConnectionString);
            con.Open();

            string query = @"
                UPDATE Module3Scholarships
                SET Title = @Title, Description = @Description,
                    Field = @Field, Amount = @Amount, Seats = @Seats,
                    MinCgpa = @MinCgpa, Deadline = @Deadline
                WHERE ScholarshipId = @Id";

            using MySqlCommand cmd = new MySqlCommand(query, con);
            AddScholarshipParameters(cmd, s);
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = s.ScholarshipId;

            if (cmd.ExecuteNonQuery() == 0)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            RunById("DELETE FROM Module3Scholarships WHERE ScholarshipId = @Id", id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Toggle(int id)
        {
            RunById(@"UPDATE Module3Scholarships
                      SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                      WHERE ScholarshipId = @Id", id);
            return RedirectToAction(nameof(Index));
        }

        private void RunById(string query, int id)
        {
            using MySqlConnection con = new MySqlConnection(ConnectionString);
            con.Open();

            using MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
            cmd.ExecuteNonQuery();
        }

        private static Scholarship ReadScholarship(MySqlDataReader reader)
        {
            return new Scholarship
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

        private static void AddScholarshipParameters(
            MySqlCommand cmd, Scholarship s)
        {
            cmd.Parameters.Add("@Title", MySqlDbType.VarChar, 200).Value = s.Title;
            cmd.Parameters.Add("@Description", MySqlDbType.Text).Value =
                (object?)s.Description ?? DBNull.Value;
            cmd.Parameters.Add("@Field", MySqlDbType.VarChar, 100).Value = s.Field;
            cmd.Parameters.Add("@Amount", MySqlDbType.Decimal).Value = s.Amount;
            cmd.Parameters.Add("@Seats", MySqlDbType.Int32).Value = s.Seats;
            cmd.Parameters.Add("@MinCgpa", MySqlDbType.Decimal).Value = s.MinCgpa;
            cmd.Parameters.Add("@Deadline", MySqlDbType.Date).Value = s.Deadline.Date;
        }
    }
}