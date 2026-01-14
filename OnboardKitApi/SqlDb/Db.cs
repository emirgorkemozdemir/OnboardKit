using Microsoft.Data.SqlClient;
using System.Data;

namespace OnboardKitApi.SqlDb
{
    public class Db
    {
        private readonly SqlConnectionFactory _factory=new SqlConnectionFactory();

        //public Db(SqlConnectionFactory factory) => _factory = factory;

        // 1) Scalar: tek değer döndürür (insert OUTPUT id, SELECT COUNT(*), vs.)
        public async Task<T?> ScalarAsync<T>(
            string sql,
            params object?[] parameters)
        {
            await using var conn = _factory.Create();
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            AddParams(cmd, parameters);

            var obj = await cmd.ExecuteScalarAsync();
            if (obj is null || obj is DBNull) return default;

            return (T)Convert.ChangeType(obj, typeof(T));
        }


        // 2) Reader: çoklu satır okur, map fonksiyonu ile liste döndürür
        public async Task<List<T>> ReadAsync<T>(
            string sql,
            Func<SqlDataReader, T> map,
            CancellationToken ct = default,
            params object?[] parameters)
        {
            await using var conn = _factory.Create();
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            AddParams(cmd, parameters);

            await using var r = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct);

            var list = new List<T>();
            while (await r.ReadAsync(ct))
                list.Add(map(r));

            return list;
        }

      

        private static void AddParams(SqlCommand cmd, params object?[] parameters)
        {
            if (parameters is null || parameters.Length == 0) return;

            foreach (var param in parameters)
            {
                if (param is null) continue;

                foreach (var p in param.GetType().GetProperties())
                {
                    var name = "@" + p.Name;
                    var value = p.GetValue(param) ?? DBNull.Value;

                    // Aynı parametre adı tekrar geldiyse overwrite et
                    if (cmd.Parameters.Contains(name))
                        cmd.Parameters[name].Value = value;
                    else
                        cmd.Parameters.AddWithValue(name, value);
                }
            }
        }
    }
}
