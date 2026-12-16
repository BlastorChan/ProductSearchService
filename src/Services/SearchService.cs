using Npgsql;
using ProductSearchService.src.Models;
using ProductSearchService.src.Repository;
using System.Text;

namespace ProductSearchService.src.Services
{
    public class SearchService(SearchRepository searchRepository)
    {
        private SearchRepository _searchRepository = searchRepository;

        public async Task<List<ProductsResult>> SearchProductsAsync(RequestBody searchParameters)
        {
            using var cmd = BuildSqlCommand(searchParameters);
            var result = await _searchRepository.ExecuteAsync(cmd);

            return result;
        }

        public async Task<List<ProductsResult>> SearchProductsAsync(string textSearch)
        {
            BuildSqlCommand(textSearch);

            return null;
        }

        private NpgsqlCommand BuildSqlCommand(RequestBody parameters) //Вынести в отдельный класс CommandBuilder
        {
            StringBuilder commandBuilder = new();

            commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            if (parameters.Brand is not null)
            {
                commandBuilder.Append("brand = @brand ");
                commandBuilder.Append("AND ");
            }

            if (parameters.Country is not null)
            {
                commandBuilder.Append("country = @country ");
                commandBuilder.Append("AND ");
            }

            if (parameters.MinPrice is not null && parameters.MaxPrice is not null) //Плохая логика. Не предусмотренны варианты когда может быть только minPrice или maxValue.
            {
                commandBuilder.Append("price BETWEEN @minPrice AND @maxPrice ");
                commandBuilder.Append("AND ");
            }

            if (parameters.MinWeight is not null && parameters.MaxWeight is not null) //Плохая логика. Тоже самое, что и с minPrice и maxValue.
            {
                commandBuilder.Append("weight BETWEEN @minWeight AND @maxWeight ");
                commandBuilder.Append("AND ");
            }

            if (parameters.Type is not null)
            {
                commandBuilder.Append("type = @type");
            }

            var sqlCommand = _searchRepository.Create(commandBuilder.ToString());
            
            if (parameters.Brand is not null)
                sqlCommand.Parameters.AddWithValue("@brand", parameters.Brand);
            if (parameters.Country is not null)
                sqlCommand.Parameters.AddWithValue("@country", parameters.Country);
            if (parameters.MinPrice is not null && parameters.MaxPrice is not null)
            {
                sqlCommand.Parameters.AddWithValue("@minPrice", parameters.MinPrice);
                sqlCommand.Parameters.AddWithValue("@maxPrice", parameters.MaxPrice);
            }
            if (parameters.MinWeight is not null && parameters.MaxWeight is not null)
            {
                sqlCommand.Parameters.AddWithValue("@minWeight", parameters.MinWeight);
                sqlCommand.Parameters.AddWithValue("@maxWeight", parameters.MaxWeight);
            }
            if (parameters.Type is not null)
                sqlCommand.Parameters.AddWithValue("@type", (int?)parameters.Type);

            return sqlCommand;
        }

        private NpgsqlCommand BuildSqlCommand(string parameters)
        {
            StringBuilder commandBuilder = new();

            commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            NpgsqlCommand sqlCommand = new(commandBuilder.ToString());

            return sqlCommand;
        }
    }
}
