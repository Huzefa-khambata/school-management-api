using System.Data;

namespace HSMS.API.Database
{
    /// <summary>
    /// Small helper used by the Add / Update / Delete repository methods.
    /// It follows the same flow as the existing repositories:
    /// CreateParameters -> AddParameter -> OpenConnection -> execute -> CloseConnection.
    /// </summary>
    public static class ProcedureHelper
    {
        /// <summary>
        /// Executes an insert stored procedure and returns the first column of the first row
        /// (for example SELECT SCOPE_IDENTITY() AS Id). Returns 0 when the procedure returns no rows.
        /// </summary>
        public static int ExecuteInsert(
            IDatabaseManager manager,
            string owner,
            string procedureName,
            params (string Name, object? Value)[] parameters)
        {
            try
            {
                manager.CreateParameters(parameters.Length);

                foreach (var parameter in parameters)
                {
                    manager.AddParameter(parameter.Name, parameter.Value);
                }

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    procedureName))
                {
                    if (reader.Read() && reader.FieldCount > 0 && reader[0] != DBNull.Value)
                    {
                        return Convert.ToInt32(reader[0]);
                    }
                }

                return 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception in {owner} - {exception.Message}",
                    exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        /// <summary>
        /// Executes an update or delete stored procedure. Any SQL error (including a
        /// THROW / RAISERROR for "record not found") surfaces as an ApplicationException.
        /// </summary>
        public static void ExecuteCommand(
            IDatabaseManager manager,
            string owner,
            string procedureName,
            params (string Name, object? Value)[] parameters)
        {
            try
            {
                manager.CreateParameters(parameters.Length);

                foreach (var parameter in parameters)
                {
                    manager.AddParameter(parameter.Name, parameter.Value);
                }

                manager.OpenConnection();

                manager.ExecuteNonQuery(CommandType.StoredProcedure, procedureName);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception in {owner} - {exception.Message}",
                    exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }
    }
}
