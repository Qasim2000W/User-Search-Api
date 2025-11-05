using DTO;
using Npgsql;
using System.Data;
using System.Text;

namespace DataAccess
{
    public class ClsSearchesData
    {
        public static Guid? Save(SearchesDto searchesDto)
        {
            try
            {
                using (var connection = new NpgsqlConnection(ClsConnecting.connection))
                using (var command = new NpgsqlCommand("sp_add_search", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    var outputId = new NpgsqlParameter("new_id", NpgsqlTypes.NpgsqlDbType.Uuid)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputId);

                    command.Parameters.AddWithValue("client_id", searchesDto.ClientId);
                    command.Parameters.AddWithValue("keyword", searchesDto.Keyword.ToString());
                    command.Parameters.AddWithValue("item_id", searchesDto.ItemId.ToString());
                    command.Parameters.AddWithValue("item_name", searchesDto.ItemName.ToString());
                    command.Parameters.AddWithValue("searched_at", searchesDto.SearchedAt==null?DBNull.Value: searchesDto.SearchedAt.Value);

                    connection.Open();
                    command.ExecuteNonQuery();

                    return outputId.Value == DBNull.Value ? null : (Guid?)outputId.Value;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving search: {ex.Message}");
                return null;
            }
        }

        public static List<SearchesDto> GetTopSearchesByClient(Guid clientId)
        {
            var result = new List<SearchesDto>();

            string sql = @"
             SELECT id, client_id, keyword, item_id, item_name, searched_at
             FROM searches
             WHERE client_id = @client_id
               AND searched_at >= NOW() - INTERVAL '30 days'
             ORDER BY searched_at DESC
             LIMIT 20;";

            using var connection = new Npgsql.NpgsqlConnection(ClsConnecting.connection);
            using var cmd = new Npgsql.NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("client_id", clientId);

            connection.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new SearchesDto(
                    reader.IsDBNull(reader.GetOrdinal("id")) ? (Guid?)null : reader.GetGuid(reader.GetOrdinal("id")),
                    reader.GetGuid(reader.GetOrdinal("client_id")),
                    new StringBuilder(reader.GetString(reader.GetOrdinal("keyword"))),
                    reader.IsDBNull(reader.GetOrdinal("item_id")) ? null : new StringBuilder(reader.GetString(reader.GetOrdinal("item_id"))),
                    reader.IsDBNull(reader.GetOrdinal("item_name")) ? null : new StringBuilder(reader.GetString(reader.GetOrdinal("item_name"))),
                    reader.IsDBNull(reader.GetOrdinal("searched_at")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("searched_at"))
                ));
            }

            return result;
        }


    }
}