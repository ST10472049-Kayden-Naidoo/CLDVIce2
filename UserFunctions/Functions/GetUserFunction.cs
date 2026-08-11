using System;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using UserFunctions.Models;

namespace UserFunctions.Functions
{
    public static class GetUserFunction
    {
        [FunctionName("GetUser")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "users/{id}")] HttpRequest req,
            string id,
            ILogger log)
        {
            log.LogInformation($"GetUser request for id={id}");

            string conn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            if (string.IsNullOrEmpty(conn))
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }

            var tableClient = new TableClient(conn, "Users");

            try
            {
                var response = await tableClient.GetEntityAsync<TableEntity>("Users", id);
                var entity = response.Value;

                var user = new User
                {
                    Id = id,
                    FirstName = entity.ContainsKey("FirstName") ? entity["FirstName"]?.ToString() : null,
                    LastName = entity.ContainsKey("LastName") ? entity["LastName"]?.ToString() : null,
                    Email = entity.ContainsKey("Email") ? entity["Email"]?.ToString() : null,
                    CreatedAt = ParseCreatedAt(entity)
                };

                return new OkObjectResult(user);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return new NotFoundResult();
            }
        }

        private static DateTime ParseCreatedAt(TableEntity entity)
        {
            if (entity.ContainsKey("CreatedAt") && entity["CreatedAt"] != null)
            {
                var val = entity["CreatedAt"];
                if (val is DateTime dt) return dt.ToUniversalTime();
                if (val is DateTimeOffset dto) return dto.UtcDateTime;
                if (DateTime.TryParse(val.ToString(), out var parsed)) return parsed.ToUniversalTime();
            }
            return DateTime.MinValue;
        }
    }
}
