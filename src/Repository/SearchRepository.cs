using Npgsql;
using ProductSearchService.src.Models;

namespace ProductSearchService.src.Repository
{
    public class SearchRepository(NpgsqlDataSource db)
    {
        private readonly NpgsqlDataSource _db = db;

        public async Task<List<ProductsResult>> ExecuteSearchAsync(CommandData commandData)
        {
            List<ProductsResult> results = [];

            using var cmd = TransformToSqlCommand(commandData.CommandText, commandData.Parameters);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(
                    new(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetDecimal(2))
                    );
            }

            return results;
        }

        private NpgsqlCommand TransformToSqlCommand(string text, Dictionary<string, object> requestParameters)
        {
            var sqlCommand = _db.CreateCommand(text);

            if (requestParameters is not null)
            {
                foreach (var parameter in requestParameters)
                {
                    sqlCommand.Parameters.AddWithValue(parameter.Key, parameter.Value);
                }
            }
            
            return sqlCommand;
        }
    }
}