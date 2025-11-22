using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SalaryProlect.Presentation.Utils.SwaggerFilters;

public class RemoveApiPrefixFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var newPaths = new OpenApiPaths();
        foreach (var path in swaggerDoc.Paths)
        {
            if (path.Key.StartsWith("/api/"))
            {
                var newKey = path.Key.Substring(4);
                newPaths.Add(newKey, path.Value);
            }
            else
            {
                newPaths.Add(path.Key, path.Value);
            }
        }

        swaggerDoc.Paths = newPaths;

        swaggerDoc.Servers = new List<OpenApiServer>
        {
            new OpenApiServer { Url = "/api" }
        };
    }
}
