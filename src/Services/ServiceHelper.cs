namespace ProductSearchService.src.Services
{
    public static class ServiceHelper
    {
        public static readonly Dictionary<string, string> ParametersName = new()
        {
            ["Brands"] = "brand",
            ["Countries"] = "country",
            ["PriceRange"] = "price",
            ["WeightRange"] = "weight",
            ["Types"] = "type",
        };
    }
}
