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
            StringBuilder commandElement = new();
            var properties = parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            _commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            var countPropertieWithValue = properties.Count(p => p.GetValue(parameters) is not null and not Array { Length: 0 });

            foreach (var property in properties.Index())
            {
                commandElement.Clear();

                switch (property.Item.Name)
                {
                    case "Brands":
                        if (parameters.Brands is null)
                            break;

                        if (parameters.Brands.Length == 0)
                            break;

                        AddPredicateIn(commandElement, "brand", parameters.Brands, property.Index, countPropertieWithValue);

                        break;

                    case "Countrys":
                        if (parameters.Countrys is null)
                            break;

                        if (parameters.Countrys.Length == 0)
                            break;

                        AddPredicateIn(commandElement, "country", parameters.Countrys, property.Index, countPropertieWithValue);
                        break;

                    case "PriceRange":
                        if (parameters.PriceRange is null)
                            break;

                        if (parameters.PriceRange.Length == 0)
                            break;

                        AddPredicateBetween(commandElement, "price", parameters.PriceRange, property.Index, countPropertieWithValue);

                        break;

                    case "WeightRange":
                        if (parameters.WeightRange is null)
                            break;

                        if (parameters.WeightRange.Length == 0)
                            break;

                        AddPredicateBetween(commandElement, "weight", parameters.WeightRange, property.Index, countPropertieWithValue);
                        break;

                    case "Types":
                        if (parameters.Types is null)
                            break;

                        if (parameters.Types.Length == 0)
                            break;

                        AddPredicateIn(commandElement, "type", parameters.Types, property.Index, countPropertieWithValue);
                        break;
                }
            }

            return new(_commandBuilder.ToString(), _requestParameters);
        }

        public string Create(string text)
        {
            StringBuilder commandBuilder = new();

            commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            return commandBuilder.ToString();
        }

        private void AddPredicateIn<T>(StringBuilder commandElement, string name, T[] values, int indexProperty, int count)
        {
            commandElement.Append($"{name} IN (");

            foreach (var (index, unit) in values.Index())
            {
                string key = $"@{name}{index}";
                T value = unit;

                commandElement.Append(key);
                _requestParameters.Add(key, value is ProductType ? Convert.ToInt32(value) : value);

                if (values.Length > index + 1)
                    commandElement.Append(", ");
            }

            commandElement.Append(") ");

            if (count + 1 > indexProperty) //Проблема с добавление AND
                commandElement.Append("AND ");

            _commandBuilder.Append(commandElement);
        }

        private void AddPredicateBetween<T>(StringBuilder commandElement, string name, T[] values, int indexProperty, int count)
        {
            commandElement.Append($"{name} BETWEEN @{name}1 and @{name}2 ");

            _requestParameters.Add($"@{name}1", values[0]);
            _requestParameters.Add($"@{name}2", values[1]);

            if (count + 1 > indexProperty) //Проблема с добавление AND
                commandElement.Append("AND ");

            _commandBuilder.Append(commandElement);
        }
    }
}
