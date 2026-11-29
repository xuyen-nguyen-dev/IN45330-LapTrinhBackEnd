# Thiết kế REST API – EduHub mini

## 1. Bảng thiết kế (registrations)

| Chức năng                              | Method | URI                                                           | Mã thành công  | Mã lỗi có thể gặp                                                                                 |
| -------------------------------------- | ------ | ------------------------------------------------------------- | -------------- | ------------------------------------------------------------------------------------------------- |
| Xem danh sách đăng ký của một khóa học | GET    | `/api/v1/courses/{courseId}/registrations`                    | 200 OK         | 404 (khóa học không tồn tại)                                                                      |
| Tạo đăng ký                            | POST   | `/api/v1/courses/{courseId}/registrations`                    | 201 Created    | 400 (body sai/thiếu memberId), 404 (khóa học hoặc thành viên không tồn tại), 409 (đã đăng ký rồi) |
| Xác nhận đăng ký                       | PATCH  | `/api/v1/registrations/{id}` (body: `{"status":"confirmed"}`) | 200 OK         | 400 (status không hợp lệ), 404 (phiếu không tồn tại), 409 (phiếu đã hủy, không thể xác nhận)      |
| Hủy đăng ký                            | DELETE | `/api/v1/registrations/{id}`                                  | 204 No Content | 404 (phiếu không tồn tại), 409 (phiếu đã hủy từ trước)                                            |

## 2. Giải thích lựa chọn thiết kế

- Danh sách và tạo đăng ký đặt dưới `courses/{courseId}` vì phiếu đăng ký _thuộc về_ một khóa học.
- "Xác nhận" không dùng URI `/confirm` (có động từ) mà dùng PATCH để đổi trường `status`.
- "Hủy" dùng DELETE và trả 204 (không có nội dung trả về). Hệ thống chỉ chuyển `status` sang `cancelled` (xóa mềm) để giữ lịch sử.
- URI có tiền tố `/api/v1` để sau này nâng cấp phiên bản mà không phá bản cũ.

## 3. Ví dụ JSON cho chức năng "Tạo đăng ký"

### Request

```http
POST /api/v1/courses/2/registrations
Content-Type: application/json

{ "memberId": 3 }
```

### Response thành công

```http
201 Created
Location: /api/v1/registrations/7
Content-Type: application/json

{ "id": 7, "memberId": 3, "courseId": 2, "status": "pending" }
```

### Response lỗi: trùng đăng ký (Problem Details – RFC 9457)

Request `{ "memberId": 2 }` (thành viên 2 đã có phiếu ở khóa 2):

```http
409 Conflict
Content-Type: application/problem+json

{
  "type": "https://eduhub.example/problems/duplicate-registration",
  "title": "Duplicate registration",
  "status": 409,
  "detail": "Thành viên 2 đã đăng ký khóa học 2.",
  "instance": "/api/v1/courses/2/registrations"
}
```

Ý nghĩa các trường: `type` là định danh loại lỗi, `title` là tên ngắn của lỗi, `status` lặp lại mã HTTP, `detail` mô tả riêng lần lỗi này, `instance` là đường dẫn của request gây lỗi.
