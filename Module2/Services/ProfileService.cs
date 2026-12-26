using MySqlConnector;
using Module2.Models;
namespace Module2.Services;

public class ProfileService(Db db)
{
    private const string Select = "SELECT p.*, u.FullName FROM StudentProfiles p JOIN Users u ON u.UserId=p.UserId";

    private static StudentProfile Map(MySqlDataReader r) => new()
    {
        UserId = (int)r["UserId"], StudentName = (string)r["FullName"],
        FatherName = (string)r["FatherName"], Cnic = (string)r["Cnic"],
        Institution = (string)r["Institution"], Address = (string)r["Address"], Degree = (string)r["Degree"],
        Semester = (int)r["Semester"], Cgpa = (decimal)r["Cgpa"],
        Attendance = (decimal)r["Attendance"], FamilyIncome = (decimal)r["FamilyIncome"],
        Status = (string)r["Status"], Remarks = r["Remarks"] as string
    };

    public StudentProfile? Get(int userId) =>
        db.Query(Select + " WHERE p.UserId=@id", Map, ("@id", userId)).FirstOrDefault();

    public List<StudentProfile> All() => db.Query(
        Select + " ORDER BY CASE p.Status WHEN 'Pending' THEN 0 ELSE 1 END, u.FullName", Map);

    // Any edit sends the profile back for verification
    public void Save(StudentProfile p)
    {
        var sql = Get(p.UserId) != null
            ? @"UPDATE StudentProfiles SET FatherName=@f, Cnic=@c, Address=@ad, Institution=@i, Degree=@d, Semester=@s,
                Cgpa=@g, Attendance=@a, FamilyIncome=@m, Status='Pending', Remarks=NULL WHERE UserId=@id"
            : @"INSERT INTO StudentProfiles(UserId,FatherName,Cnic,Address,Institution,Degree,Semester,Cgpa,Attendance,FamilyIncome)
                VALUES(@id,@f,@c,@ad,@i,@d,@s,@g,@a,@m)";
        db.Execute(sql,
            ("@id", p.UserId), ("@f", p.FatherName), ("@c", p.Cnic), ("@ad", p.Address), ("@i", p.Institution),
            ("@d", p.Degree), ("@s", p.Semester), ("@g", p.Cgpa), ("@a", p.Attendance), ("@m", p.FamilyIncome));
    }

    public bool Review(int userId, int adminId, bool approve, string? remarks) => db.Execute(
        @"UPDATE StudentProfiles SET Status=@s, Remarks=@r, ReviewedBy=@a, ReviewedAt=NOW()
          WHERE UserId=@id AND Status='Pending'",
        ("@s", approve ? "Approved" : "Rejected"), ("@r", remarks), ("@a", adminId), ("@id", userId)) == 1;
}
