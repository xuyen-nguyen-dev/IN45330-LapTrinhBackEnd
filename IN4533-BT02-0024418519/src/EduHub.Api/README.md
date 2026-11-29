# IN4533-BT02-0024418519 – EduHub mini

- Họ tên: NGUYỄN THỊ HỒ NGỌC BẢO XUYÊN
- MSSV: 0024418519

## 1. Cách cài PostgreSQL

Em cài PostgreSQL 16 bằng Docker bằng lệnh:

```
docker run --name eduhub-pg -e POSTGRES_PASSWORD=<mật khẩu của bạn> -e POSTGRES_DB=eduhub -p 5432:5432 -d postgres:16
```

Kết nối bằng psql: `docker exec -it eduhub-pg psql -U postgres -d eduhub`

Ảnh kết nối thành công:

![Kết nối](docs/images/01-ket-noi.png)

## 2. Cách chạy cơ sở dữ liệu (chạy từ đầu bằng 3 file SQL)

```
docker cp sql/. eduhub-pg:/sql
docker exec eduhub-pg psql -U postgres -d eduhub -f /sql/01-schema.sql
docker exec eduhub-pg psql -U postgres -d eduhub -f /sql/02-seed.sql
docker exec eduhub-pg psql -U postgres -d eduhub -f /sql/03-queries.sql
```

## 3. Cách chạy API (Minimal API)

1. Cài .NET SDK.
2. Tạo file `src/EduHub.Api/appsettings.Development.json` với chuỗi kết nối chứa mật khẩu của bạn (file này không đưa lên GitHub).
3. Chạy:

```
cd src/EduHub.Api
dotnet run --urls http://localhost:5000
```

## 4. Tài liệu và ảnh minh họa

- Thiết kế API: [docs/api.md](docs/api.md)
- Lệnh kiểm thử curl: [docs/requests.md](docs/requests.md)
- Ảnh chụp màn hình: thư mục `docs/images/`
