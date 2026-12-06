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
    //return Results.StatusCode(StatusCodes.Status501NotImplemented);

    if (!await CourseExists(conn, courseId))
        return NotFound($"Course {courseId} does not exist.");

    // Parameterised query: never concatenate user input into SQL.
    await using var cmd = new NpgsqlCommand("""
        SELECT r.id, r.member_id, m.full_name, r.course_id, r.status
        FROM registrations r
        JOIN members m ON m.id = r.member_id
        WHERE r.course_id = @courseId
        ORDER BY r.id
        """, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    var list = new List<RegistrationDto>();
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
        list.Add(new RegistrationDto(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2),
                                     reader.GetInt32(3), reader.GetString(4)));
    return Results.Ok(list);
});

// TODO(bt02-3.2): choose one write endpoint, for example
//   app.MapPost("/api/v1/courses/{courseId:int}/registrations", ...)
//   -> 201 Created with a Location header, or 409 Conflict (Problem Details) on a duplicate registration.
//   Hint: a duplicate raises PostgresException with SqlState == PostgresErrorCodes.UniqueViolation.

app.Run();
