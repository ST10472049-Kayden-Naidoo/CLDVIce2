using System;
using System.IO;
using System.Text.Json;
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
    public static class CreateUserFunction
    {
        [FunctionName("CreateUser")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "users")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("CreateUser HTTP trigger function received a request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(requestBody))
            {
                return new BadRequestObjectResult("Request body is empty. Expecting JSON payload.");
            }

            User? user;
            try
            {
                user = JsonSerializer.Deserialize<User>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                log.LogError(ex, "Invalid JSON");
                return new BadRequestObjectResult("Invalid JSON payload.");
            }

            if (user == null)
            {
                return new BadRequestObjectResult("Invalid user payload.");
            }

            if (string.IsNullOrEmpty(user.Id))
            {
                user.Id = Guid.NewGuid().ToString();
            }
            user.CreatedAt = DateTime.UtcNow;

            string conn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            if (string.IsNullOrEmpty(conn))
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }

            var tableClient = new TableClient(conn, "Users");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("Users", user.Id)
            {
                { "FirstName", user.FirstName ?? string.Empty },
                { "LastName", user.LastName ?? string.Empty },
                { "Email", user.Email ?? string.Empty },
                { "CreatedAt", user.CreatedAt }
            };

            await tableClient.AddEntityAsync(entity);

            return new CreatedResult($"/api/users/{user.Id}", user);
        }
    }
}
