using System.Reflection;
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

        [HttpPost("GetProductsWithParameters")]
        public async Task<ActionResult<List<ProductsResult>>> GetProductsWithParametrsAsync([FromBody] RequestBody requestBody)
        {
            if (requestBody is null)
                return BadRequest();

            List<ProductsResult>? result = null;

            if (!BodyHasAnyValue(requestBody))
            {
                result = await _searchService.SearchProductsAsync();

                return Ok(result);
            }

            result = await (_searchService.SearchProductsAsync(requestBody));

            return Ok(result);
        }

        private bool BodyHasAnyValue(RequestBody parameters)
        {
            var propertys = parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in propertys)
            {
                var result = (Array)property.GetValue(parameters);

                if (result.Length > 0)
                    return true;
            }

            return false;
        }
    }
}
