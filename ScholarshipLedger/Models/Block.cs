using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;

namespace ScholarshipLedger.Models;

/// <summary>One entry of the hash-chained ledger.</summary>
public class Block
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Index { get; set; }
    public string Time { get; set; } = "";
    public string Type { get; set; } = "";      // GENESIS | DONATION | RELEASE
    public string Pool { get; set; } = "";
    public string Who { get; set; } = "";
    public string Semester { get; set; } = "-";
    public long Amount { get; set; }
    public string PrevHash { get; set; } = "";
    public string Hash { get; set; } = "";

    /// <summary>SHA-256 over ALL block data + previous hash.</summary>
    public string ComputeHash()
    {
        var raw = $"{Index}{Time}{Type}{Pool}{Who}{Semester}{Amount}{PrevHash}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();
    }

    public bool HasValidHash() => ComputeHash() == Hash;

    public static Block Genesis()
    {
        var b = new Block
        {
            Index = 0, Time = Now(), Type = "GENESIS", Pool = "-", Who = "System",
            Semester = "-", Amount = 0, PrevHash = "0"
        };
        b.Hash = b.ComputeHash();
        return b;
    }

    public static Block Create(Block previous, string type, string pool, string who, string semester, long amount)
    {
        var b = new Block
        {
            Index = previous.Index + 1, Time = Now(), Type = type, Pool = pool,
            Who = who, Semester = semester, Amount = amount, PrevHash = previous.Hash
        };
        b.Hash = b.ComputeHash();
        return b;
    }

    private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
}
