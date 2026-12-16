using ProductSearchService.src.Models;
using System.Text;

namespace ProductSearchService.src.Services
{
    public class CommandBuilder
    {
        public CommandData BuildCommand()
        {
            StringBuilder commandBuilder = new();
            commandBuilder.Append("SELECT id, name, price FROM products_catalog");

            return new(commandBuilder.ToString(), null);
        }

        public CommandData BuildCommand(RequestBody parameters) //Переделать логику составления SQL строки. Формирование строки должно быть более гибким. Такое нагромождение if ов не ок.
        {
            StringBuilder commandBuilder = new();
            commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            Dictionary<string, object> requestParameters = [];

            if (parameters.Brand is not null)
            {
                commandBuilder.Append("brand = @brand ");

                requestParameters.Add("@brand", parameters.Brand);
            }

            if (parameters.Brand is not null && parameters.Country is not null)
                commandBuilder.Append("AND ");

            if (parameters.Country is not null)
            {
                commandBuilder.Append("country = @country ");

                requestParameters.Add("@country", parameters.Country);
            }

            if (parameters.Country is not null && parameters.MinPrice is not null && parameters.MaxPrice is not null)
                commandBuilder.Append("AND ");

            if (parameters.MinPrice is not null && parameters.MaxPrice is not null)
            {
                commandBuilder.Append("price BETWEEN @minPrice AND @maxPrice ");

                requestParameters.Add("@minPrice", parameters.MinPrice);
                requestParameters.Add("@maxPrice", parameters.MaxPrice);
            }

            if (parameters.MinPrice is not null && parameters.MaxPrice is not null &&
                    parameters.MinWeight is not null && parameters.MaxWeight is not null)
                commandBuilder.Append("AND ");

            if (parameters.MinWeight is not null && parameters.MaxWeight is not null)
            {
                commandBuilder.Append("weight BETWEEN @minWeight AND @maxWeight ");

                requestParameters.Add("@minWeight", parameters.MinWeight);
                requestParameters.Add("@maxWeight", parameters.MaxWeight);
            }

            if (parameters.MinWeight is not null && parameters.MaxWeight is not null && parameters.Type is not null)
                commandBuilder.Append("AND ");

            if (parameters.Type is not null)
            {
                commandBuilder.Append("type = @type");

                requestParameters.Add("@type", (int?)parameters.Type);
            }

            Console.WriteLine(commandBuilder.ToString());

            return new(commandBuilder.ToString(), requestParameters);
        }

        public string BuildCommand(string text)
        {
            StringBuilder commandBuilder = new();

            commandBuilder.Append("SELECT id, name, price FROM products_catalog WHERE ");

            //ЖОПА

            return commandBuilder.ToString();
        }
    }
}
