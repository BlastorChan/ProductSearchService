using Microsoft.AspNetCore.Mvc;
using ProductSearchService.src.Models;
using ProductSearchService.src.Services;

namespace ProductSearchService.src.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController(SearchService searchService) : ControllerBase
    {
        private readonly SearchService _searchService = searchService;

        [HttpPost("products")]
        public async Task<ActionResult<List<ProductsResult>>> GetProducts([FromBody] RequestBody requestBody)
        {
            if (requestBody is null)
                return BadRequest();

            List<ProductsResult>? result = null;

            if (!ControllerHelper.BodyHasAnyValue(requestBody))
            {
                result = await _searchService.SearchProductsAsync();
                return Ok(result);
            }

            result = await (_searchService.SearchProductsAsync(requestBody));
            return Ok(result);
        }
    }
}
