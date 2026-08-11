# User Functions (Azure Functions - Table Storage)

This project contains three Azure Functions (HTTP Trigger) that demonstrate creating and reading user entities from Azure Table Storage.

Functions
- POST /api/users — CreateUser: accepts JSON user data and stores it in Azure Table Storage.
- GET  /api/users/{id} — GetUser: retrieves a single user by id.
- GET  /api/users — GetAllUsers: returns all users in the table.

Quick start
1. Open the solution in Visual Studio (or VS Code with C# and Azure Functions extensions).
2. Configure storage connection: In local.settings.json set AzureWebJobsStorage to an Azure Storage connection string or use the Azurite emulator (default in this repo: UseDevelopmentStorage=true).
3. Run the Functions project (F5). The Functions host usually runs at http://localhost:7071
4. Use Postman collection in postman/Postman_collection_UserFunctions.json to test the endpoints.

Notes
- Do NOT commit real secrets. local.settings.json is included for convenience but avoid committing production connection strings.

Attributions / References
- Azure Functions .NET developer guide: https://learn.microsoft.com/azure/azure-functions/dotnet
- Azure.Data.Tables docs: https://learn.microsoft.com/dotnet/api/azure.data.tables
- Postman: https://www.postman.com/

