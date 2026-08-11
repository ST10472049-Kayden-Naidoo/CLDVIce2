using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using UserFunctions.Models;

namespace UserFunctions.Functions
{
    public static class GetAllUsersFunction
    {
        [FunctionName("GetAllUsers")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "users")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("GetAllUsers request received.");

            string conn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            if (string.IsNullOrEmpty(conn))
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }

            var tableClient = new TableClient(conn, "Users");
            var users = new List<User>();

            await foreach (var entity in tableClient.QueryAsync<TableEntity>(filter: "PartitionKey eq 'Users'"))
            {
                var user = new User
                {
                    Id = entity.RowKey,
                    FirstName = entity.ContainsKey("FirstName") ? entity["FirstName"]?.ToString() : null,
                    LastName = entity.ContainsKey("LastName") ? entity["LastName"]?.ToString() : null,
                    Email = entity.ContainsKey("Email") ? entity["Email"]?.ToString() : null,
                    CreatedAt = ParseCreatedAt(entity)
                };
                users.Add(user);
            }

            return new OkObjectResult(users);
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
