using ProductSearchService.src.Models;
using System.Reflection;
using System.Text;

namespace ProductSearchService.src.Services
{
    public class CommandFactory
    {
        private StringBuilder _commandBuilder = new();
        private Dictionary<string, object> _requestParameters = [];

        public CommandData Create()
        {
            StringBuilder commandBuilder = new();
            commandBuilder.Append("SELECT id, name, price FROM products_catalog");

            return new(commandBuilder.ToString(), null);
        }

        public CommandData Create(RequestBody parameters)
        {
            var properties = parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var countPropertieWithValue = properties.Count(p => p.GetValue(parameters) is not null and not Array { Length: 0 });

            _commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            List<StringBuilder> commandElements = [];

            foreach (var property in properties)
            {
                switch (property.Name)
                {
                    case "Brands":
                        if (parameters.Brands is null)
                            break;

                        if (parameters.Brands.Length == 0)
                            break;

                        commandElements.Add(AddPredicateIn("brand", parameters.Brands));

                        break;

                    case "Countrys":
                        if (parameters.Countrys is null)
                            break;

                        if (parameters.Countrys.Length == 0)
                            break;

                        commandElements.Add(AddPredicateIn("country", parameters.Countrys));
                        break;

                    case "PriceRange":
                        if (parameters.PriceRange is null)
                            break;

                        if (parameters.PriceRange.Length == 0)
                            break;

                        commandElements.Add(AddPredicateBetween("price", parameters.PriceRange));

                        break;

                    case "WeightRange":
                        if (parameters.WeightRange is null)
                            break;

                        if (parameters.WeightRange.Length == 0)
                            break;

                        commandElements.Add(AddPredicateBetween("weight", parameters.WeightRange));
                        break;

                    case "Types":
                        if (parameters.Types is null)
                            break;

                        if (parameters.Types.Length == 0)
                            break;

                        commandElements.Add(AddPredicateIn("type", parameters.Types));
                        break;
                }
            }

            foreach (var element in commandElements)
            {
                if (commandElements.LastOrDefault() != element)
                    element.Append("AND ");

                _commandBuilder.Append(element);
            }

            return new(_commandBuilder.ToString(), _requestParameters);
        }

        private StringBuilder AddPredicateIn<T>(string name, T[] values)
        {
            StringBuilder element = new();
            element.Append($"{name} IN (");

            foreach (var (index, unit) in values.Index())
            {
                string key = $"@{name}{index}";
                T value = unit;

                element.Append(key);
                _requestParameters.Add(key, value is ProductType ? Convert.ToInt32(value) : value);

                if (values.Length > index + 1)
                    element.Append(", ");
            }

            element.Append(") ");

            return element;
        }

        private StringBuilder AddPredicateBetween<T>(string name, T[] values)
        {
            StringBuilder element = new();
            element.Append($"{name} BETWEEN @{name}1 and @{name}2 ");

            if (values.Length is 1)
            {
                _requestParameters.Add($"@{name}1", 0);
                _requestParameters.Add($"@{name}2", values[0]);
            }
            else if (values.Length is 2)
            {
                _requestParameters.Add($"@{name}1", values[0]);
                _requestParameters.Add($"@{name}2", values[1]);
            }

            return element;
        }
    }
}
