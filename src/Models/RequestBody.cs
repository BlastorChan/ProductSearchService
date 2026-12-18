namespace ProductSearchService.src.Models
{
    public class RequestBody
    {
        //public string? Text { get; set; }
        public string[] Brands { get; set; }
        public string[] Countrys { get; set; }
        public decimal[] PriceRange { get; set; }
        public int[] WeightRange { get; set; }
        public ProductType[] Types { get; set; }
    }
}
