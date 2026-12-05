# Thiết kế REST API — registrations

Tiền tố chung: `/api/v1`. Định dạng dữ liệu: JSON (`application/json`); lỗi theo Problem Details (`application/problem+json`, RFC 9457).

<!-- TODO(bt02-2.1): hoàn thiện bảng. URI dùng danh từ số nhiều, không chứa động từ. -->

## 2.1. Bảng thiết kế

| Chức năng                              | Method  | URI                                                            | Mã thành công        | Mã lỗi có thể gặp                                                                                                          |
| -------------------------------------- | ------- | -------------------------------------------------------------- | -------------------- | -------------------------------------------------------------------------------------------------------------------------- |
| Xem danh sách đăng ký của một khoá học | `GET`   | `/api/v1/courses/{courseId}/registrations`                     | 200                  | 404 (khoá học không tồn tại)                                                                                               |
| Tạo đăng ký                            | `POST`  | `/api/v1/courses/{courseId}/registrations`                     | 201 (kèm `Location`) | 400 (thiếu hoặc sai `memberId`), 404 (khoá học hoặc thành viên không tồn tại), 409 (trùng đăng ký hoặc khoá học đã đủ chỗ) |
| Xác nhận đăng ký                       | `PATCH` | `/api/v1/registrations/{id}` với body `{"status":"confirmed"}` | 200                  | 400 (status không hợp lệ), 404 (không có phiếu), 409 (phiếu đã bị huỷ)                                                     |
| Huỷ đăng ký                            | `PATCH` | `/api/v1/registrations/{id}` với body `{"status":"cancelled"}` | 200                  | 400, 404, 409 (phiếu đã bị huỷ)                                                                                            |

## JSON mẫu cho chức năng tạo đăng ký

<!-- TODO(bt02-2.2): request, response thành công (201) và response lỗi trùng đăng ký (409, Problem Details RFC 9457). -->
