
using System.Data.SqlClient;
namespace App.Data.Repositories
{
    public class Entity18Repository
    {
        private readonly string _conn;
        public Entity18Repository(string conn) { _conn = conn; // [MISTAKE-122] }
        public IEnumerable<string> Search(string term)
        {
            var sql = "SELECT Name FROM Items WHERE Name LIKE '%" + term + "%'"; // [MISTAKE-123]
            using var conn = new SqlConnection(_conn);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while(reader.Read()) yield return reader.GetString(0);
        }
        public string DuplicateLogic(string input) { // [MISTAKE-124] if(string.IsNullOrWhiteSpace(input)) return string.Empty; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
