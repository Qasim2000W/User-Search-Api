# User Search API

This is a small Web API that saves user searches and returns the most popular items searched by users for each client.

How to Run the Project
1. Prerequisites

.NET SDK 8.0 or later installed on your machine.

PostgreSQL installed and running.

Ensure the uuid-ossp extension is enabled in your database:
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
A code editor or IDE such as Visual Studio or VS Code.

2. Setup the Database
Create a new PostgreSQL database named earthlink_db (or any name you prefer).
Run the SQL script included in the project, which contains:
The clients table
The searches table
All stored procedures (Add, Get, Update, Delete, Top Searches)

-Make sure your connection string in appsettings.json is configured correctly:
"ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=earthlink_db;Username=postgres;Password=yourpassword"
}

3. Build and Run the API

Open the project in Visual Studio or VS Code.
From the terminal inside the project folder, run:
dotnet build
dotnet run

By default, the API will be available at:
https://localhost:7053

You can access Swagger UI to explore the endpoints:
https://localhost:7053/swagger

Example Requests
1. Add a New Client
POST /api/EarthlinkApi/AddNewClient?ClientName=ExampleClient


Response:

{
  "id": "generated-guid",
  "name": "ExampleClient",
  "createdAt": "2025-11-05T12:00:00Z"
}

2. Save a Search
POST /api/EarthlinkApi/SaveSearch
Content-Type: application/json
{
  "clientId": "client-guid",
  "keyword": "laptop",
  "itemId": "item123",
  "itemName": "Dell Laptop",
  "searchedAt": "2025-11-05T12:30:00Z"
}


Response:

{
  "id": "generated-guid",
  "clientId": "client-guid",
  "keyword": "laptop",
  "itemId": "item123",
  "itemName": "Dell Laptop",
  "searchedAt": "2025-11-05T12:30:00Z"
}

3. Get Top 20 Searches for a Client
GET /api/EarthlinkApi/GetTopSearchesByClient?clientId=client-guid


Response:

[
  {
    "id": "search-guid",
    "clientId": "client-guid",
    "keyword": "laptop",
    "itemId": "item123",
    "itemName": "Dell Laptop",
    "searchedAt": "2025-11-05T12:30:00Z"
  },
  ...
]

Notes / Additional Information
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
