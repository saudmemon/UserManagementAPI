# User Management API

A simple ASP.NET Core Web API for managing users. This project was built as part of three learning activities using Microsoft Copilot for code generation, debugging, middleware implementation, and testing.

## Features

- In-memory user storage
- Create, read, update, and delete users
- Name and email validation
- Duplicate user ID protection
- Consistent error responses
- Request and response logging
- Development bearer-token authentication

## Technologies

- ASP.NET Core
- C#
- .NET 10
- Minimal APIs
- In-memory collection

## Run the API

From the project directory, run:

```powershell
dotnet run --launch-profile http
```

The API runs at:

```text
http://localhost:5159
```

## Authentication

All API requests require this development token:

```text
Authorization: Bearer dev-token
```

The token is intentionally hard-coded for this classroom exercise. It must be replaced with a secure identity provider and token validation before production use.

## API Endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/users` | Return all users |
| GET | `/users/{id}` | Return one user |
| POST | `/users` | Create a user |
| PUT | `/users/{id}` | Update a user |
| DELETE | `/users/{id}` | Delete a user |

## Example Requests

### Create a user

```http
POST http://localhost:5159/users
Authorization: Bearer dev-token
Content-Type: application/json

{
  "id": 1,
  "name": "Saud Ahmed",
  "email": "saud@example.com"
}
```

### Get all users

```http
GET http://localhost:5159/users
Authorization: Bearer dev-token
```

### Update a user

```http
PUT http://localhost:5159/users/1
Authorization: Bearer dev-token
Content-Type: application/json

{
  "id": 1,
  "name": "Saud Updated",
  "email": "saud.updated@example.com"
}
```

### Delete a user

```http
DELETE http://localhost:5159/users/1
Authorization: Bearer dev-token
```

## Expected Responses

- `200 OK`: successful GET request
- `201 Created`: user created
- `204 No Content`: user updated or deleted
- `400 Bad Request`: invalid user data or mismatched IDs
- `401 Unauthorized`: missing or invalid token
- `404 Not Found`: user does not exist
- `409 Conflict`: duplicate user ID
- `500 Internal Server Error`: unexpected server error

## Testing

Requests for VS Code REST Client testing are available in `UserManagementAPI.http`. Postman can also be used with the endpoint table above.

Run a build check with:

```powershell
dotnet build
```

## Data Storage

Users are stored in memory and are deleted when the application stops. A production version should use a persistent database such as SQL Server, PostgreSQL, or another supported data store.
