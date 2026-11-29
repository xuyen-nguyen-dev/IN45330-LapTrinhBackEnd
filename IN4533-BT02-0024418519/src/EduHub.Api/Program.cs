using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Đọc chuỗi kết nối từ cấu hình (không viết cứng mật khẩu trong code)
var connString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Default");
var dataSource = NpgsqlDataSource.Create(connString);

var app = builder.Build();

// ---------- GET: danh sách đăng ký của một khóa học ----------
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId) =>
{
    // 1) Khóa học có tồn tại không?
    await using (var check = dataSource.CreateCommand("SELECT 1 FROM courses WHERE id = @id"))
    {
        check.Parameters.AddWithValue("id", courseId);
        if (await check.ExecuteScalarAsync() is null)
        {
            return Results.Problem(
                type: "https://eduhub.example/problems/course-not-found",
                title: "Course not found",
                statusCode: 404,
                detail: $"Không có khóa học với id = {courseId}.");
        }
    }

    // 2) Lấy danh sách. Dùng THAM SỐ @courseId, KHÔNG nối chuỗi vào câu SQL
    await using var cmd = dataSource.CreateCommand(@"
        SELECT r.id, r.member_id, m.full_name, r.course_id, r.status
        FROM registrations r
        JOIN members m ON m.id = r.member_id
        WHERE r.course_id = @courseId
        ORDER BY r.id");
    cmd.Parameters.AddWithValue("courseId", courseId);

    var list = new List<object>();
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        list.Add(new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            fullName = reader.GetString(2),
            courseId = reader.GetInt32(3),
            status = reader.GetString(4)
        });
    }
    return Results.Ok(list);
});

// ---------- POST: tạo đăng ký ----------
app.MapPost("/api/v1/courses/{courseId:int}/registrations",
    async (int courseId, CreateRegistrationRequest body) =>
{
    if (body.MemberId <= 0)
    {
        return Results.Problem(
            type: "https://eduhub.example/problems/invalid-request",
            title: "Invalid request",
            statusCode: 400,
            detail: "memberId phải là số nguyên dương.");
    }

    try
    {
        await using var cmd = dataSource.CreateCommand(@"
            INSERT INTO registrations (member_id, course_id)
            VALUES (@memberId, @courseId)
            RETURNING id, status");
        cmd.Parameters.AddWithValue("memberId", body.MemberId);
        cmd.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        var created = new
        {
            id = reader.GetInt32(0),
            memberId = body.MemberId,
            courseId,
            status = reader.GetString(1)
        };
        return Results.Created($"/api/v1/registrations/{created.id}", created);
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
    {
        // Database báo trùng (UNIQUE member_id + course_id) -> dịch sang 409
        return Results.Problem(
            type: "https://eduhub.example/problems/duplicate-registration",
            title: "Duplicate registration",
            statusCode: 409,
            detail: $"Thành viên {body.MemberId} đã đăng ký khóa học {courseId}.",
            instance: $"/api/v1/courses/{courseId}/registrations");
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
    {
        // Không có thành viên hoặc khóa học đó -> 404
        return Results.Problem(
            type: "https://eduhub.example/problems/not-found",
            title: "Member or course not found",
            statusCode: 404,
            detail: "Thành viên hoặc khóa học không tồn tại.");
    }
});

app.Run();

record CreateRegistrationRequest(int MemberId);