namespace ProductSearchService.src.Models
{
    public class CommandData(string commandText, Dictionary<string, object>? parameters = null)
    {
        public string CommandText { get; set; } = commandText;
        public Dictionary<string, object>? Parameters { get; set; } = parameters;
    }
}
