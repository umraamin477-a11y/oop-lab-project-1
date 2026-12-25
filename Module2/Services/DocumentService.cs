using Module2.Models;
namespace Module2.Services;

public class DocumentService(Db db, IWebHostEnvironment env)
{
    private static readonly string[] Allowed = [".pdf", ".png", ".jpg", ".jpeg"];
    private string Folder => Path.Combine(env.ContentRootPath, "Uploads");   // not public

    public List<Document> For(int userId) => db.Query(
        "SELECT DocumentId,UserId,DocType,StoredName,OriginalName FROM Documents WHERE UserId=@id",
        r => new Document(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetString(4)),
        ("@id", userId));

    public bool Upload(int userId, string docType, IFormFile? file)
    {
        var ext = Path.GetExtension(file?.FileName ?? "").ToLowerInvariant();
        if (file == null || file.Length == 0 || file.Length > 5_000_000 || !Allowed.Contains(ext)) return false;

        Directory.CreateDirectory(Folder);
        var stored = Guid.NewGuid().ToString("N") + ext;
        using (var stream = File.Create(Path.Combine(Folder, stored))) file.CopyTo(stream);

        db.Execute(@"INSERT INTO Documents(UserId,DocType,StoredName,OriginalName) VALUES(@u,@t,@s,@o);
            UPDATE StudentProfiles SET Status='Pending', Remarks=NULL WHERE UserId=@u;",
            ("@u", userId), ("@t", docType), ("@s", stored), ("@o", Path.GetFileName(file.FileName)));
        return true;
    }

    public string PathOf(Document d) => Path.Combine(Folder, d.StoredName);
}
