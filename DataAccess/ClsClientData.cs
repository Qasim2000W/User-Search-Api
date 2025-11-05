using DTO;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class ClsClientData
    {
        public static Tuple<Guid?, DateTime?> AddClient(StringBuilder clientName)
        {
            using (var connection = new NpgsqlConnection(ClsConnecting.connection))
            using (var command = new NpgsqlCommand("sp_add_client", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("clientname", clientName.ToString());

                var outputIdParam = new NpgsqlParameter("new_client_id", NpgsqlTypes.NpgsqlDbType.Uuid)
                {
                    Direction = ParameterDirection.Output
                };
                var outputCreatedAtParam = new NpgsqlParameter("new_created_at", NpgsqlTypes.NpgsqlDbType.TimestampTz)
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(outputIdParam);
                command.Parameters.Add(outputCreatedAtParam);

                connection.Open();
                command.ExecuteNonQuery();

                Guid? newId = outputIdParam.Value == DBNull.Value ? null : (Guid?)outputIdParam.Value;
                DateTime? createdAt = outputCreatedAtParam.Value == DBNull.Value ? null : (DateTime?)outputCreatedAtParam.Value;

                return new Tuple<Guid?, DateTime?>(newId, createdAt);
            }
        }

        public static ClientDTO? GetClientById(Guid clientId)
        {
            using (var connection = new NpgsqlConnection(ClsConnecting.connection))
            using (var command = new NpgsqlCommand("sp_get_client_by_id", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("clientid", clientId);

                var outIdParam = new NpgsqlParameter("out_id", NpgsqlTypes.NpgsqlDbType.Uuid)
                {
                    Direction = ParameterDirection.Output
                };
                var outNameParam = new NpgsqlParameter("out_name", NpgsqlTypes.NpgsqlDbType.Text)
                {
                    Direction = ParameterDirection.Output
                };
                var outCreatedAtParam = new NpgsqlParameter("out_created_at", NpgsqlTypes.NpgsqlDbType.TimestampTz)
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(outIdParam);
                command.Parameters.Add(outNameParam);
                command.Parameters.Add(outCreatedAtParam);

                connection.Open();
                command.ExecuteNonQuery();

                if (outIdParam.Value == DBNull.Value)
                    return null;

                return new ClientDTO ((Guid)outIdParam.Value, new StringBuilder(outNameParam.Value.ToString()), (DateTime?)outCreatedAtParam.Value);
            }
        }

        public static ClientDTO? GetClientByName(StringBuilder ClientName)
        {
            using (var connection = new NpgsqlConnection(ClsConnecting.connection))
            using (var command = new NpgsqlCommand("sp_get_client_by_Name", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("clientname", ClientName.ToString());

                var outIdParam = new NpgsqlParameter("out_id", NpgsqlTypes.NpgsqlDbType.Uuid)
                {
                    Direction = ParameterDirection.Output
                };
               
                var outCreatedAtParam = new NpgsqlParameter("out_created_at", NpgsqlTypes.NpgsqlDbType.TimestampTz)
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(outIdParam);
                
                command.Parameters.Add(outCreatedAtParam);
                connection.Open();
                command.ExecuteNonQuery();

                if (outIdParam.Value == DBNull.Value)
                    return null;

                return new ClientDTO((Guid)outIdParam.Value, ClientName, (DateTime?)outCreatedAtParam.Value);
            }
        }

        public static bool UpdateClient(ClientDTO clientDTO)
        {
            using (var connection = new NpgsqlConnection(ClsConnecting.connection))
            using (var command = new NpgsqlCommand("sp_update_client", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("clientid", clientDTO.Id);
                command.Parameters.AddWithValue("clientname", clientDTO.Name.ToString());

                if (clientDTO.CreatedAt.HasValue)
                    command.Parameters.AddWithValue("createdat", clientDTO.CreatedAt.Value);
                else
                    command.Parameters.AddWithValue("createdat", DBNull.Value);

                connection.Open();
                command.ExecuteNonQuery();

                return true;
            }
        }

        public static bool DeleteClient(Guid clientId)
        {
            using (var connection = new NpgsqlConnection(ClsConnecting.connection))
            using (var command = new NpgsqlCommand("sp_delete_client_by_id", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("client_id", clientId);

                var outParam = new NpgsqlParameter("rows_affected", NpgsqlTypes.NpgsqlDbType.Integer)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outParam);

                connection.Open();
                command.ExecuteNonQuery();

                int rowsAffected = Convert.ToInt32(outParam.Value);
                return rowsAffected > 0;
            }
        }
    }
}