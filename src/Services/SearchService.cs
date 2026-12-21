using ProductSearchService.src.Models;
using ProductSearchService.src.Repository;

namespace ProductSearchService.src.Services
{
    public class SearchService(SearchRepository searchRepository)
    {
        private SearchRepository _searchRepository = searchRepository;

        public async Task<List<ProductsResult>> SearchProductsAsync()
        {
            var commandFactory = new CommandFactory();

            var commandString = commandFactory.Create();
            var result = await _searchRepository.ExecuteSearchAsync(commandString);

            return result;
        }

        public async Task<List<ProductsResult>> SearchProductsAsync(RequestBody searchParameters)
        {
            var commandFactory = new CommandFactory();

            var commandString = commandFactory.Create(searchParameters);
            var result = await _searchRepository.ExecuteSearchAsync(commandString);

            return result;
        }

        //public async Task<List<ProductsResult>> SearchProductsAsync(string textSearch)
        //{
        //    var commandFactory = new CommandFactory();

        //    commandFactory.Create(textSearch);

        //    return null;
        //}
    }
}
