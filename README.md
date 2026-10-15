# AGVS-Backend

API dùng chung cho Web Portal, Launcher và Unity của hệ thống mô phỏng AGVS. .NET 10, kiến trúc 3 lớp
(API → BLL → DAL), PostgreSQL + MongoDB.

## Chạy nhanh

```bash
docker compose up -d postgres mongo
dotnet tool restore
git config core.hooksPath .githooks
dotnet run --project src/AGVS.API
```

Mở http://localhost:5000/scalar để thử API. Lần chạy đầu tự tạo bảng + dữ liệu demo.

Tài khoản demo (chỉ máy dev): `trainee` (Launcher), `instructor` / `manager` / `admin` (Portal) — mật khẩu
`Agvs@123`.

| Lệnh                     | Việc                         |
| ------------------------ | ---------------------------- |
| `dotnet build`           | build, phải 0 warning        |
| `dotnet test`            | unit test                    |
| `dotnet format whitespace AGVS.slnx` | sửa định dạng    |

Postgres của AGVS chạy cổng **5433** (tránh trùng Postgres khác trên máy).

## Trước khi code

Đọc [`AGENTS.md`](./AGENTS.md) (kiến trúc 3 lớp, quy ước, mã lỗi, Git) và [`PROGRESS.md`](./PROGRESS.md) (tiến
độ). Xong task thì cập nhật `PROGRESS.md`.
