using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace OnboardKitApi.SqlDb
{
    public sealed class SqlConnectionFactory
    {
        private readonly string _cs;
        public SqlConnectionFactory()
        {
            _cs = "Data Source=.;Initial Catalog=OnboardKitDB;Integrated Security=True;TrustServerCertificate=True";
        }

        public SqlConnection Create() => new SqlConnection(_cs);
    }
}
