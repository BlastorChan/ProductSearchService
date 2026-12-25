using ProductSearchService.src.Models;
using System.Reflection;
using System.Text;

namespace ProductSearchService.src.Services
{
    public class CommandBuilder
    {
        private RequestBody _parameters = new();
        private readonly StringBuilder _commandBuilder = new();
        private readonly Dictionary<string, object> _requestParameters = [];

        public CommandData Create()
        {
            _parameters = new();

            _commandBuilder.Clear();
            _requestParameters.Clear();

            return new(_commandBuilder.Append("SELECT id, name, price FROM products_catalog").ToString(), null);
        }

        public CommandData Create(RequestBody parameters)
        {
            _parameters = parameters;

            _commandBuilder.Clear();
            _requestParameters.Clear();

            List<StringBuilder> commandElements = [];
            var properties = _parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            _commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            foreach (var property in properties)
            {
                var result = Case(property);

                if (result is null)
                    continue;

                commandElements.Add(result);
            }

            foreach (var element in commandElements)
            {
                if (commandElements.LastOrDefault() != element)
                    element.Append("AND ");

                _commandBuilder.Append(element);
            }

            _parameters = new();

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
                _requestParameters.Add(key, value is Enum ? Convert.ToInt32(value) : value);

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
            else
            {
                values.Sort();

                _requestParameters.Add($"@{name}1", values[0]);
                _requestParameters.Add($"@{name}2", values[1]);
            }

            return element;
        }

        private StringBuilder? Case(PropertyInfo property)
        {
            var name = ServiceHelper.ParametersName[property.Name];
            var tempValue = property.GetValue(_parameters);

            if (tempValue is null)
                return null;

            var valueType = tempValue.GetType();

            switch (tempValue)
            {
                case string[] stringValue when valueType == typeof(string[]):
                    if (stringValue.Length == 0)
                        return null;

                    return AddPredicateIn(name, stringValue);

                case decimal[] decimalValue when valueType == typeof(decimal[]):
                    if (decimalValue.Length == 0)
                        return null;

                    return AddPredicateBetween(name, decimalValue);

                case int[] intValue when valueType == typeof(int[]):
                    if (intValue.Length == 0)
                        return null;

                    return AddPredicateBetween(name, intValue);

                case ProductType[] enumValue when valueType == typeof(ProductType[]):
                    if (enumValue.Length == 0)
                        return null;

                    return AddPredicateIn(name, enumValue);

                default:
                    return null;
            }
        }
    }
}
