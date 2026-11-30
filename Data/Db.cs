using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using CardPortal.Models;
namespace CardPortal.Data;

public class Db {
    private readonly string _cs;
    public Db(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default");
    private SqlConnection Open() { var c = new SqlConnection(_cs); c.Open(); return c; }
    private static object V(object o) => o ?? DBNull.Value;

    public static string Hash(string pwd) {
        var salt = RandomNumberGenerator.GetBytes(16);
        var h = Rfc2898DeriveBytes.Pbkdf2(pwd, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(h);
    }
    public static bool Verify(string pwd, string stored) {
        var p = stored.Split('.'); if (p.Length != 2) return false;
        var h = Rfc2898DeriveBytes.Pbkdf2(pwd, Convert.FromBase64String(p[0]), 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(h, Convert.FromBase64String(p[1]));
    }

    public void SeedAdmin() {
        using var c = Open();
        using var chk = new SqlCommand("SELECT COUNT(*) FROM Users", c);
        if ((int)chk.ExecuteScalar() > 0) return;
        using var ins = new SqlCommand("INSERT Users(UserName,PasswordHash,FullName) VALUES('admin',@h,'Administrator')", c);
        ins.Parameters.AddWithValue("@h", Hash("Admin@123")); ins.ExecuteNonQuery();
    }
    public string ValidateUser(string user, string pwd) {
        using var c = Open();
        using var cmd = new SqlCommand("SELECT PasswordHash, FullName FROM Users WHERE UserName=@u", c);
        cmd.Parameters.AddWithValue("@u", user);
        using var r = cmd.ExecuteReader();
        return r.Read() && Verify(pwd, r.GetString(0)) ? r.GetString(1) : null;
    }

    public bool CardExists(string no) {
        using var c = Open();
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM CardHolders WHERE CardNumber=@n", c);
        cmd.Parameters.AddWithValue("@n", no); return (int)cmd.ExecuteScalar() > 0;
    }
    public int AddCardHolder(CardHolder h) {
        using var c = Open();
        using var cmd = new SqlCommand(@"INSERT CardHolders(CardNumber,HolderName,DateOfBirth,Gender,Phone,Email,Address,RegistrationDate)
            OUTPUT INSERTED.CardHolderId VALUES(@n,@name,@dob,@g,@p,@e,@a,@r)", c);
        cmd.Parameters.AddWithValue("@n", h.CardNumber.Trim());
        cmd.Parameters.AddWithValue("@name", h.HolderName.Trim());
        cmd.Parameters.AddWithValue("@dob", V(h.DateOfBirth));
        cmd.Parameters.AddWithValue("@g", V(h.Gender));
        cmd.Parameters.AddWithValue("@p", V(h.Phone));
        cmd.Parameters.AddWithValue("@e", V(h.Email));
        cmd.Parameters.AddWithValue("@a", V(h.Address));
        cmd.Parameters.AddWithValue("@r", h.RegistrationDate);
        return (int)cmd.ExecuteScalar();
    }
    private static CardHolder Map(SqlDataReader r) => new() {
        CardHolderId = (int)r["CardHolderId"], CardNumber = (string)r["CardNumber"], HolderName = (string)r["HolderName"],
        DateOfBirth = r["DateOfBirth"] as DateTime?, Gender = r["Gender"] as string, Phone = r["Phone"] as string,
        Email = r["Email"] as string, Address = r["Address"] as string, RegistrationDate = (DateTime)r["RegistrationDate"]
    };
    public List<CardHolder> Search(SearchVm s) {
        var list = new List<CardHolder>();
        using var c = Open();
        using var cmd = new SqlCommand(@"SELECT TOP 200 * FROM CardHolders
            WHERE (@name IS NULL OR HolderName LIKE '%'+@name+'%')
              AND (@no   IS NULL OR CardNumber LIKE '%'+@no+'%')
              AND (@from IS NULL OR RegistrationDate >= @from)
              AND (@to   IS NULL OR RegistrationDate <= @to)
            ORDER BY RegistrationDate DESC, CardHolderId DESC", c);
        cmd.Parameters.AddWithValue("@name", string.IsNullOrWhiteSpace(s.Name) ? DBNull.Value : s.Name.Trim());
        cmd.Parameters.AddWithValue("@no", string.IsNullOrWhiteSpace(s.CardNumber) ? DBNull.Value : s.CardNumber.Trim());
        cmd.Parameters.AddWithValue("@from", V(s.From));
        cmd.Parameters.AddWithValue("@to", V(s.To));
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(Map(r));
        return list;
    }
    public CardHolder Get(int id) {
        using var c = Open();
        CardHolder h = null;
        using (var cmd = new SqlCommand("SELECT * FROM CardHolders WHERE CardHolderId=@i", c)) {
            cmd.Parameters.AddWithValue("@i", id);
            using var r = cmd.ExecuteReader(); if (r.Read()) h = Map(r);
        }
        if (h == null) return null;
        using var fc = new SqlCommand("SELECT * FROM FamilyMembers WHERE CardHolderId=@i ORDER BY FamilyMemberId", c);
        fc.Parameters.AddWithValue("@i", id);
        using var fr = fc.ExecuteReader();
        while (fr.Read()) h.Family.Add(new FamilyMember {
            FamilyMemberId = (int)fr["FamilyMemberId"], CardHolderId = id, MemberName = (string)fr["MemberName"],
            Relationship = (string)fr["Relationship"], DateOfBirth = fr["DateOfBirth"] as DateTime?,
            Gender = fr["Gender"] as string, Phone = fr["Phone"] as string });
        return h;
    }
    public void AddFamily(FamilyMember m) {
        using var c = Open();
        using var cmd = new SqlCommand(@"INSERT FamilyMembers(CardHolderId,MemberName,Relationship,DateOfBirth,Gender,Phone)
            VALUES(@c,@n,@r,@d,@g,@p)", c);
        cmd.Parameters.AddWithValue("@c", m.CardHolderId);
        cmd.Parameters.AddWithValue("@n", m.MemberName.Trim());
        cmd.Parameters.AddWithValue("@r", m.Relationship);
        cmd.Parameters.AddWithValue("@d", V(m.DateOfBirth));
        cmd.Parameters.AddWithValue("@g", V(m.Gender));
        cmd.Parameters.AddWithValue("@p", V(m.Phone));
        cmd.ExecuteNonQuery();
    }
    public void DeleteFamily(int id) {
        using var c = Open();
        using var cmd = new SqlCommand("DELETE FamilyMembers WHERE FamilyMemberId=@i", c);
        cmd.Parameters.AddWithValue("@i", id); cmd.ExecuteNonQuery();
    }
}
