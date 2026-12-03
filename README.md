# TodoList Web API

Backend quản lý công việc cá nhân theo tài liệu `Du_an_TodoList.docx`, dùng ASP.NET Core/.NET 10, EF Core và SQL Server.

## 1. Cấu trúc và cách hiểu

Luồng một request đi qua:

`Controller (Web) -> Service interface (Core) -> Service implementation (Infrastructure) -> SQL Server`

- `TodoList.SharedKernel`: DTO cho request/response và lỗi API.
- `TodoList.Core`: entity và interface mô tả các nghiệp vụ; không phụ thuộc Web hay SQL Server.
- `TodoList.Infrastructure`: EF Core, cấu hình bảng, lưu dữ liệu và phần thực thi nghiệp vụ.
- `TodoList.Web`: endpoint, JWT, middleware lỗi, validation, Swagger và cấu hình ứng dụng.

Tách lớp giúp thay đổi HTTP hoặc database mà không viết lại toàn bộ nghiệp vụ. Khi lần theo lỗi, bắt đầu ở controller để xem dữ liệu đầu vào, đi tiếp qua interface/service, rồi kiểm tra câu truy vấn và cấu hình EF.

## 2. Chạy lần đầu

### Điều kiện

- .NET 10 SDK
- SQL Server đang chạy (LocalDB, SQL Server Express hoặc SQL Server)
- Công cụ EF Core 10 để tạo/cập nhật database

Trong thư mục dự án:

```powershell
dotnet user-secrets init --project src\TodoList.Web
dotnet user-secrets set "Jwt:Key" "thay-bang-chuoi-ngau-nhien-it-nhat-32-byte" --project src\TodoList.Web
```

`Jwt:Key` chỉ dùng để ký token. Không đưa key thật vào `appsettings.json` hoặc Git. Chuỗi mẫu ở trên cần được thay bằng giá trị ngẫu nhiên đủ dài.

Nếu SQL Server không ở `localhost`, đặt connection string riêng:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=TodoListDb;Trusted_Connection=True;TrustServerCertificate=True" --project src\TodoList.Web
```

Để có tài khoản Admin đầu tiên, có thể cấu hình các giá trị sau bằng User Secrets. Seeder chỉ thêm tài khoản khi email đó chưa tồn tại:

```powershell
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project src\TodoList.Web
dotnet user-secrets set "BootstrapAdmin:FullName" "Todo Admin" --project src\TodoList.Web
dotnet user-secrets set "BootstrapAdmin:Password" "thay-bang-mat-khau-manh" --project src\TodoList.Web
```

Database sử dụng số nguyên tự tăng (`Id` lần lượt là 1, 2, 3...). Các trạng thái và độ ưu tiên được gửi dưới dạng chữ:

- Trạng thái: `Todo`, `InProgress`, `Done`
- Độ ưu tiên: `Low`, `Medium`, `High`
- Vai trò tài khoản: `User`, `Admin`

Migration `UseIntegerIds` tạo lại bảng `Users` và `Tasks`. Chỉ chạy migration này khi không cần giữ dữ liệu cũ.

Khởi tạo schema và chạy:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.14
dotnet ef database update --project src\TodoList.Infrastructure --startup-project src\TodoList.Web
dotnet build TodoList.slnx
dotnet run --project src\TodoList.Web
```

Nếu máy đã cài `dotnet-ef` phiên bản khác, cập nhật tool lên 10.0.14 trước khi chạy migration. Migrations nằm trong `src\TodoList.Infrastructure\Data\Migrations`.

Swagger: `https://localhost:7239/swagger` hoặc `http://localhost:5210/swagger` theo launch profile.

## 3. API chính

| Nhóm | Endpoint | Mô tả |
|---|---|---|
| Auth | `POST /api/auth/register` | Đăng ký role `User`; mật khẩu tối thiểu 8 ký tự, có chữ hoa, chữ thường và số |
| Auth | `POST /api/auth/login` | Đăng nhập, trả JWT hết hạn sau 60 phút |
| Auth | `GET /api/auth/me` | Thông tin tài khoản hiện tại, không bao giờ trả password hash |
| Auth | `PUT /api/auth/password` | Đổi mật khẩu sau khi xác minh mật khẩu cũ |
| Tasks | `POST /api/tasks` | Tạo task; `UserId` lấy từ JWT |
| Tasks | `GET /api/tasks` | Lọc, sắp xếp và phân trang; chỉ lấy task của người đang đăng nhập |
| Tasks | `GET /api/tasks/{id}` | Chi tiết task thuộc về người đang đăng nhập |
| Tasks | `PUT /api/tasks/{id}` | Cập nhật task, cần gửi `rowVersion` mới nhất |
| Tasks | `PATCH /api/tasks/{id}/status` | Đổi trạng thái và đồng bộ `completedAt` |
| Tasks | `DELETE /api/tasks/{id}` | Xoá mềm |
| Tasks | `GET /api/tasks/overdue` | Task quá hạn chưa hoàn thành |
| Admin | `GET /api/admin/users` | Tìm user theo email, phân trang |
| Admin | `PUT /api/admin/users/{id}/lock` | Khoá/mở khoá user; Admin không tự khoá mình |
| Admin | `GET /api/admin/stats` | Tổng user/task và số lượng task theo trạng thái |

Mọi API Task yêu cầu `Authorization: Bearer <accessToken>`. API Admin yêu cầu role `Admin`.

Ví dụ lọc task:

```text
GET /api/tasks?status=Todo&priority=High&keyword=report&dueFrom=2026-12-01T00:00:00Z&page=1&pageSize=20&sortBy=dueDate&sortDirection=asc
```

Ví dụ cập nhật task: lấy `rowVersion` từ response GET gần nhất rồi gửi lại trong body PUT. Sau khi cập nhật thành công, dùng `rowVersion` mới trong lần cập nhật sau.

## 4. Quy tắc cốt lõi

- **Không tin `UserId` từ client:** controller lấy ID từ claim của JWT; service luôn lọc theo `UserId`.
- **Chống IDOR:** truy vấn chi tiết/cập nhật/xoá ghép `taskId` với `userId`; task của người khác được coi như không tồn tại và trả 404.
- **Xung đột cập nhật:** SQL Server `rowversion` được gửi về dạng Base64. Nếu bản gửi lên cũ, EF không cập nhật dòng nào và API trả 409.
- **Xoá mềm:** query filter ẩn task có `DeleteFlag = true`; dữ liệu không bị xoá vật lý.
- **Khoá tài khoản:** đăng nhập bị từ chối, đồng thời mọi request dùng JWT cũ đều kiểm tra lại `IsLocked` trong database.
- **Lỗi API:** body có dạng `{ "code": "...", "message": "...", "errors": { "field": ["..."] } }`.

## 5. Đọc lỗi và tự xử lý

| Triệu chứng | Nguyên nhân thường gặp | Cách kiểm tra/sửa |
|---|---|---|
| App dừng ngay với thông báo thiếu `Jwt:Key` | Chưa cấu hình signing key | Đặt User Secret `Jwt:Key`, tối thiểu 32 byte; không ghi key vào source |
| Lỗi kết nối SQL / `Login failed` | Sai instance, connection string, quyền SQL hoặc SQL Server chưa chạy | Xác nhận SQL Server service/instance; đặt lại `ConnectionStrings:DefaultConnection`; chạy lại `dotnet ef database update` |
| Thiếu bảng hoặc `Invalid object name` | Chưa áp dụng migration vào đúng database | Kiểm tra connection string, sau đó chạy `dotnet ef database update` |
| `401` | Token thiếu, sai chữ ký, hết hạn, hoặc user đã bị khoá | Đăng nhập lại; kiểm tra `Jwt:Issuer`, `Jwt:Audience`, `Jwt:Key` có giống nhau khi phát và xác minh token không |
| `403` | Đã đăng nhập nhưng role không đủ hoặc tài khoản bị khoá | Admin API cần role `Admin`; kiểm tra trạng thái khoá |
| Task trả `404` dù ID có tồn tại | Task có thể thuộc user khác hoặc đã xoá mềm | Đây là hành vi bảo vệ dữ liệu; xác nhận user/token và `DeleteFlag` |
| PUT trả `409 CONCURRENCY_CONFLICT` | Một request khác cập nhật task trước | GET lại task, ghép thay đổi cần thiết và gửi `rowVersion` mới nhất |
| `400 VALIDATION_ERROR` | Body/query sai định dạng, trạng thái/độ ưu tiên không nằm trong danh sách trên, thiếu field, hoặc `dueDate` tạo task ở quá khứ | Xem `errors` theo từng field; sửa đúng kiểu và gửi lại |
| EF báo không tương thích | `dotnet-ef`/`Microsoft.EntityFrameworkCore.Design` khác major với EF Core | Dùng bản 10.x; kiểm tra bằng `dotnet ef --version` |

Khi debug, xem `code`, `message`, `errors` trước; sau đó đặt breakpoint tại action controller và service tương ứng. Middleware chỉ trả chi tiết lỗi đã biết; lỗi hệ thống 500 được ghi log phía server nhưng không lộ stack trace cho client.

## 6. Gợi ý học và mở rộng

1. Theo một request đăng ký từ DTO -> controller -> `IAuthService` -> `AuthService` -> `AppDbContext`.
2. Tự thêm một filter cho danh sách task, đảm bảo filter chạy trên `IQueryable` trước khi phân trang.
3. Thử gửi cùng một `rowVersion` từ hai request PUT: request đầu thành công, request sau phải nhận 409.
4. Thử gọi task của user A bằng token user B: kết quả phải là 404, không phải 403 để tránh tiết lộ task có tồn tại hay không.
