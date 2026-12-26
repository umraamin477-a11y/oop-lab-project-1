using FintechImpactDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FintechImpactDashboard.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;

        public DashboardController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel();
            string connectionString = _configuration.GetConnectionString("DefaultConnection") ?? "";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string summaryQuery = @"
                    SELECT
                        ISNULL((SELECT SUM(Amount) FROM Donations), 0) AS TotalRaised,
                        ISNULL((SELECT SUM(Amount) FROM Disbursements), 0) AS TotalDisbursed,
                        (SELECT COUNT(DISTINCT StudentId) FROM Disbursements) AS StudentsSupported";

                using (var command = new SqlCommand(summaryQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.TotalRaised = Convert.ToDecimal(reader["TotalRaised"]);
                        model.TotalDisbursed = Convert.ToDecimal(reader["TotalDisbursed"]);
                        model.StudentsSupported = Convert.ToInt32(reader["StudentsSupported"]);
                        model.RemainingBalance = model.TotalRaised - model.TotalDisbursed;
                    }
                }

                string studentsQuery = @"
                    SELECT
                        s.StudentId,
                        s.FullName,
                        s.Department,
                        ISNULL((SELECT SUM(d.Amount) FROM Disbursements d WHERE d.StudentId = s.StudentId), 0) AS TotalReceived,
                        ISNULL((SELECT TOP 1 a.GPA FROM AcademicResults a WHERE a.StudentId = s.StudentId ORDER BY a.ResultId DESC), 0) AS LatestGpa,
                        ISNULL((SELECT STRING_AGG(CAST(a.GPA AS varchar(10)), ', ') WITHIN GROUP (ORDER BY a.ResultId) FROM AcademicResults a WHERE a.StudentId = s.StudentId), '') AS GpaHistory
                    FROM Students s
                    ORDER BY s.StudentId";

                using (var command = new SqlCommand(studentsQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.Students.Add(new StudentProgress
                        {
                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            FullName = reader["FullName"].ToString() ?? "",
                            Department = reader["Department"].ToString() ?? "",
                            TotalReceived = Convert.ToDecimal(reader["TotalReceived"]),
                            LatestGpa = Convert.ToDecimal(reader["LatestGpa"]),
                            GpaHistory = reader["GpaHistory"].ToString() ?? ""
                        });
                    }
                }
            }

            return View(model);
        }
    }
}