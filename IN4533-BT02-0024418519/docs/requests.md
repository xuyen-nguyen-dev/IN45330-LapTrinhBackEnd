# Các lệnh curl kiểm thử EduHub API

## 1. Xem danh sách đăng ký của khóa 2 → dự kiến 200 OK

curl -i http://localhost:5000/api/v1/courses/2/registrations

## 2. Tạo đăng ký (thành viên 3, khóa 2) → dự kiến 201 Created

curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d '{"memberId": 3}'

## 3. Xác nhận phiếu số 5 → dự kiến 200 OK

curl -i -X PATCH http://localhost:5000/api/v1/registrations/5 -H "Content-Type: application/json" -d '{"status": "confirmed"}'

## 4. Hủy phiếu số 3 → dự kiến 204 No Content

curl -i -X DELETE http://localhost:5000/api/v1/registrations/3

## Các ca lỗi (thêm cho bài đầy đủ)

### Tạo đăng ký bị trùng → dự kiến 409 Conflict

curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d '{"memberId": 2}'

### Khóa học không tồn tại → dự kiến 404 Not Found

curl -i http://localhost:5000/api/v1/courses/999/registrations
