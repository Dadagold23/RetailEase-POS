using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Web.Http.Description;

namespace NEXTEP.Gateway.API.Filters
{
    /// <summary>
    /// Add response types
    /// </summary>
    public class AddResponseTypes : IOperationFilter
    {
        /// <summary>
        /// Applies the filter
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="schemaRegistry"></param>
        /// <param name="apiDescription"></param>
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            operation.produces = new List<string>
            {
                "application/json"
            };
        }
    }
}