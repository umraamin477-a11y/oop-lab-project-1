using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace FintechPortal.Controllers;

public class ContactRequest
{
    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, StringLength(20)] public string Phone { get; set; } = "";
    [Required, StringLength(2000)] public string Message { get; set; } = "";
}

[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    private readonly string _connection;

    public ContactController(IConfiguration config) =>
        _connection = config.GetConnectionString("DefaultConnection")!;

    [HttpPost]
    public async Task<IActionResult> Send(ContactRequest request)
    {
        await using var con = new MySqlConnection(_connection);
        await con.OpenAsync();

        // Table na ho to pehli baar khud ban jati hai
        await using (var create = new MySqlCommand(@"
            CREATE TABLE IF NOT EXISTS ContactMessages (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                FirstName VARCHAR(50) NOT NULL,
                LastName VARCHAR(50) NOT NULL,
                Email VARCHAR(150) NOT NULL,
                Phone VARCHAR(20) NOT NULL,
                Message VARCHAR(2000) NOT NULL,
                CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            )", con))
        {
            await create.ExecuteNonQueryAsync();
        }

        await using var insert = new MySqlCommand(@"
            INSERT INTO ContactMessages (FirstName, LastName, Email, Phone, Message)
            VALUES (@first, @last, @email, @phone, @message)", con);
        insert.Parameters.AddWithValue("@first", request.FirstName);
        insert.Parameters.AddWithValue("@last", request.LastName);
        insert.Parameters.AddWithValue("@email", request.Email);
        insert.Parameters.AddWithValue("@phone", request.Phone);
        insert.Parameters.AddWithValue("@message", request.Message);
        await insert.ExecuteNonQueryAsync();

        return Ok(new { message = "Saved" });
    }
}
