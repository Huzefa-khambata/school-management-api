using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HSMS.API.Database
{
    public class DatabaseManager : IDatabaseManager
    {
        private SqlConnection? _connection;
        private SqlCommand? _command;

        public DatabaseManager(IConfiguration configuration)
        {
            ConnectionHelper.ConnectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? string.Empty;
        }

        public void CreateParameters(int parameterCount)
        {
            _command = new SqlCommand();
        }

        public void AddParameter(string parameterName, object? value)
        {
            _command!.Parameters.AddWithValue(
                parameterName,
                value ?? DBNull.Value);
        }

        public void OpenConnection()
        {
            _connection = new SqlConnection(
                ConnectionHelper.ConnectionString);

            _connection.Open();
            _command!.Connection = _connection;
        }

        public IDataReader ExecuteReader(
            CommandType commandType,
            string commandText)
        {
            _command!.CommandType = commandType;
            _command.CommandText = commandText;

            return _command.ExecuteReader();
        }

        public int ExecuteNonQuery(
            CommandType commandType,
            string commandText)
        {
            _command!.CommandType = commandType;
            _command.CommandText = commandText;

            return _command.ExecuteNonQuery();
        }

        public void CloseConnection()
        {
            if (_connection != null)
            {
                if (_connection.State != ConnectionState.Closed)
                {
                    _connection.Close();
                }

                _connection.Dispose();
                _connection = null;
            }

            if (_command != null)
            {
                _command.Dispose();
                _command = null;
            }
        }
    }
}