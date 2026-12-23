using ProductSearchService.src.Models;
using System.Reflection;

namespace ProductSearchService.src.Controllers
{
    public static class ControllerHelper
    {
        public static bool BodyHasAnyValue(RequestBody parameters)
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
