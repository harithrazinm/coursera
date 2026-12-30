using UserManagementAPI.Middleware;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<UserStore>();

var app = builder.Build();

// Order matters: errors first, then authentication, then request logging.
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

var users = app.MapGroup("/api/users");

users.MapGet("/", (UserStore store) => Results.Ok(store.GetAll()));

users.MapGet("/{id:int}", (int id, UserStore store) =>
    store.Get(id) is { } user ? Results.Ok(user) : NotFound(id));

users.MapPost("/", (UserRequest request, UserStore store) =>
{
    var input = request.Normalize();
    if (input.Validate() is { Count: > 0 } errors)
        return Results.ValidationProblem(errors);

    return store.TryAdd(input, out var user)
        ? Results.Created($"/api/users/{user!.Id}", user)
        : DuplicateEmail();
});

users.MapPut("/{id:int}", (int id, UserRequest request, UserStore store) =>
{
    var input = request.Normalize();
    if (input.Validate() is { Count: > 0 } errors)
        return Results.ValidationProblem(errors);

    return store.Update(id, input, out var user) switch
    {
        UpdateResult.Updated => Results.Ok(user),
        UpdateResult.DuplicateEmail => DuplicateEmail(),
        _ => NotFound(id)
    };
});

users.MapDelete("/{id:int}", (int id, UserStore store) =>
    store.Delete(id) ? Results.NoContent() : NotFound(id));

app.Run();

static IResult NotFound(int id) =>
    Results.NotFound(new { error = $"User {id} was not found." });

static IResult DuplicateEmail() =>
    Results.Conflict(new { error = "A user with this email already exists." });
