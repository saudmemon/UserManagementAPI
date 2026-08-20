using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Middleware;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<UserService>();
var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/users", (UserService userService) =>
{
    return Results.Ok(userService.GetAll());
});

app.MapGet("/users/{id}", (int id, UserService userService) =>
{
    User? user = userService.GetById(id);

    if (user is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(user);
});

app.MapPost("/users", (User user, UserService userService) =>
{
    Dictionary<string, string[]> validationErrors = ValidateUser(user);

    if (validationErrors.Count > 0)
    {
        return Results.ValidationProblem(validationErrors);
    }

    if (userService.GetById(user.Id) is not null)
    {
        return Results.Conflict($"A user with ID {user.Id} already exists.");
    }

    userService.Add(user);

    return Results.Created($"/users/{user.Id}", user);
});

app.MapPut("/users/{id}", (int id, User user, UserService userService) =>
{
    Dictionary<string, string[]> validationErrors = ValidateUser(user);

    if (validationErrors.Count > 0)
    {
        return Results.ValidationProblem(validationErrors);
    }

    if (user.Id != id)
    {
        return Results.BadRequest("The route ID must match the user ID in the request body.");
    }

    bool updated = userService.Update(id, user);

    if (!updated)
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});

app.MapDelete("/users/{id}", (int id, UserService userService) =>
{
    bool deleted = userService.Delete(id);

    if (!deleted)
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});
app.Run();

static Dictionary<string, string[]> ValidateUser(User user)
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(user);

    Validator.TryValidateObject(user, validationContext, validationResults, validateAllProperties: true);

    return validationResults
        .GroupBy(result => result.MemberNames.FirstOrDefault() ?? string.Empty)
        .ToDictionary(
            group => group.Key,
            group => group.Select(result => result.ErrorMessage ?? "Invalid value.").ToArray());
}

