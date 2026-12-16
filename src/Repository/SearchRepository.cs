using Npgsql;
using ProductSearchService.src.Models;

namespace ProductSearchService.src.Repository
{
    public class SearchRepository(NpgsqlDataSource db)
    {
        private readonly NpgsqlDataSource _db = db;

        public async Task<List<ProductsResult>> ExecuteAsync(NpgsqlCommand cmd)
        {
            List<ProductsResult> results = [];

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(
                    new(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2))
                    );
            }

            return results;
        }

        public NpgsqlCommand Create(string commandLine) => _db.CreateCommand(commandLine);
    }
}
