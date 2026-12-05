using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");
builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// GET /api/v1/courses/{courseId}/registrations
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId, NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    // TODO(bt02-3.2): run a SELECT with parameter @courseId (never concatenate strings into SQL),
    //                 read the rows into a list and return Results.Ok(list).
    //                 Return a 404 Problem Details when the course does not exist (optional).
    return Results.StatusCode(StatusCodes.Status501NotImplemented);
});

// TODO(bt02-3.2): choose one write endpoint, for example
//   app.MapPost("/api/v1/courses/{courseId:int}/registrations", ...)
//   -> 201 Created with a Location header, or 409 Conflict (Problem Details) on a duplicate registration.
//   Hint: a duplicate raises PostgresException with SqlState == PostgresErrorCodes.UniqueViolation.

app.Run();
