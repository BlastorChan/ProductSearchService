using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductSearchService.src.Models;
using ProductSearchService.src.Services;

namespace ProductSearchService.src.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    public class SearchController(SearchService searcService) : ControllerBase
    {
        private readonly SearchService _searchService = searcService;

        [HttpGet("{searchText}", Name = "GetProductsByText")]
        public async Task<ActionResult<List<ProductsResult>>> GetProductsByTextAsync(string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
                return BadRequest();

            var result = await _searchService.SearchProductsAsync(searchText);

            return Ok(result);
        }

        [HttpPost("GetProductsWithParameters")]
        public async Task<ActionResult<List<ProductsResult>>> GetProductsWithParametrsAsync([FromBody] RequestBody searchRequest)
        {
            var result = await (_searchService.SearchProductsAsync(searchRequest));

            return Ok(result);
        }
    }
}
