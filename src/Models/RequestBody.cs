using System.Text.Json;

namespace ProductSearchService.src.Models
{
    public class RequestBody
    {
        public string? Text { get; set; }
        public string? Brand { get; set; }
        public string? Country { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinWeight { get; set; }
        public int? MaxWeight { get; set; }
        public ProductType? Type { get; set; }
        //public JsonElement? Specifications { get; set; }
    }
}
