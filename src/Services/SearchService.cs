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
            var commandBuilder = new CommandBuilder();

            var commandString = commandBuilder.BuildCommand(searchParameters);
            var result = await _searchRepository.ExecuteSearchAsync(commandString);

            return result;
        }

        public async Task<List<ProductsResult>> SearchProductsAsync(string textSearch)
        {
            var commandBuilder = new CommandBuilder();

            commandBuilder.BuildCommand(textSearch);

            return null;
        }
    }
}
