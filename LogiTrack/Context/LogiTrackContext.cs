using Microsoft.Data.SqlClient;
using System.Data;

namespace LogiTrack.Context
{
    public class LogiTrackContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public LogiTrackContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("connectionkey");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    }
}
