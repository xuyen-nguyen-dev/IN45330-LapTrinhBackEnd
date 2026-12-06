# EduHub mini — Bài tập 02 (starter)

Khung bài làm cho [Bài tập 02](../../../02_Bai-tap/bai-tap-02-csdl-api.html), môn **IN4533 — Lập trình Back End**. Em hoàn thiện các chỗ có ghi chú `TODO(bt02-…)`.

```
sql/01-schema.sql   sql/02-seed.sql   sql/03-queries.sql   # Phần 1
docs/api.md         docs/requests.md                        # Phần 2 và 3.1
src/                Minimal API (khung)                     # Phần 3.2
docker-compose.yml  PostgreSQL cho máy chưa cài sẵn
```

Tìm việc cần làm: `grep -rn "TODO(bt02" .` (hoặc Ctrl+Shift+F trong VS Code).

## Bắt đầu

1. Cài PostgreSQL:
   - Docker: `docker compose up -d` (CSDL `eduhub_bt02`, người dùng và mật khẩu `postgres`, cổng 5432);
2. Nạp CSDL:

```bash
# Docker:
docker compose exec -T postgres psql -U postgres -d eduhub_bt02 < sql/01-schema.sql
docker compose exec -T postgres psql -U postgres -d eduhub_bt02 < sql/02-seed.sql
docker compose exec -T postgres psql -U postgres -d eduhub_bt02 < sql/03-queries.sql
```

Kết quả của `03-queries.sql`: (a) 3 dòng (Lê Minh Khoa, Nguyễn Văn An, Trần Thị Bích Ngọc); (b) 4 dòng — Lập trình Web 3, Cơ sở dữ liệu 2, Lập trình Back End 2, Phát triển phần mềm hướng đối tượng 0; (c) 1 dòng (Huỳnh Quốc Bảo).

<!-- 3. Chạy API (cần .NET SDK 10): `cd src && dotnet run` → `http://localhost:5000`.

Khung hiện biên dịch được; endpoint `GET` trả `501 Not Implemented` cho tới khi em làm xong `TODO(bt02-3.2)`. -->

3. Chạy API (cần .NET SDK 10):

```bash
cd src
dotnet run                    # http://localhost:5000
```

Đổi kết nối bằng biến môi trường (không sửa mật khẩu thật vào tệp commit):

```bash
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=eduhub_bt02;Username=postgres;Password=postgres"
```

Thử nhanh: `curl -i http://localhost:5000/api/v1/courses/2/registrations`. Đủ các lệnh `curl` và mã trạng thái dự kiến nằm trong [`docs/requests.md`](docs/requests.md).

| Endpoint                                        | Mã                                      |
| ----------------------------------------------- | --------------------------------------- |
| `GET /api/v1/courses/{courseId}/registrations`  | 200, 404                                |
| `POST /api/v1/courses/{courseId}/registrations` | 201, 400, 404, 409 (trùng hoặc hết chỗ) |
| `PATCH /api/v1/registrations/{id}`              | 200, 400, 404, 409                      |

## Nộp bài

Kho GitHub công khai `IN4533-BT02-<MSSV>` theo cấu trúc trong đề; thêm ảnh chụp màn hình vào `docs/images/`. Không đưa mật khẩu thật lên GitHub.
