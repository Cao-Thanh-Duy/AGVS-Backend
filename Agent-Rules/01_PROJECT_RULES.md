# 01_PROJECT_RULES.md — Quy tắc & kiến trúc AGVS-Backend

> File này dành cho **AI Agent (Claude Code, Cursor, Copilot, Codex…) và thành viên nhóm**. Đọc HẾT trước khi viết
> dòng code đầu tiên. Đi kèm với [`03_PROGRESS.md`](./03_PROGRESS.md) (tiến độ + quyết định gần nhất).
> Repo anh em: AGVS-Web, AGVS-Launcher — cùng quy trình, cùng mã lỗi, cùng quy tắc Git.

## 0. Quy trình bắt buộc cho Agent

1. Đọc HẾT thư mục `Agent-Rules/` theo thứ tự 00 → 03 (file này là 01) → trong `03_PROGRESS.md` đọc kỹ (mục "Đang mở" + 3 mục nhật ký gần nhất).
2. Làm task theo đúng ID trên GitHub Project (ví dụ `CB-1.1`, `1.6`). Không làm lan sang task khác.
3. Trước khi báo xong: `dotnet build` (0 warning — warning là lỗi) · `dotnet test` qua · chạy API với
   `docker compose up -d postgres` và gọi thử endpoint vừa làm (Scalar `/scalar` hoặc curl).
4. **Cập nhật `03_PROGRESS.md`**: thêm 1 mục nhật ký lên ĐẦU phần Nhật ký, sửa bảng trạng thái.
5. Đổi quy ước/kiến trúc/thư viện/mã lỗi → **sửa luôn file quy tắc liên quan trong `Agent-Rules/` trong cùng commit**, ghi "Ảnh hưởng Agent-Rules: …".
6. **Đổi hợp đồng API** (thêm/sửa endpoint, field, mã lỗi) → ghi vào `03_PROGRESS.md` mục "Thay đổi hợp đồng API" để
   nhóm Web/Launcher/Unity sinh lại type. Không đổi field đã có mà không báo.

## 1. Bối cảnh

AGVS (Airport Ground Vehicle Simulation System) — mô phỏng đào tạo xe **BLISS-FOX F16D** (kéo đẩy tàu bay dùng
towbar) và **BLISS-FOX F4D** (xe đầu kéo). Backend là API **dùng chung** cho 3 client:

| Client             | Ai dùng                                   | Gọi gì                                                        |
| ------------------ | ----------------------------------------- | ------------------------------------------------------------- |
| Web (Landing W-00) | khách, học viên                           | `/health`, `/launcher/releases/latest` (công khai)            |
| Web Portal         | Admin, TrainingManager, Instructor        | quản trị người dùng, xe, kịch bản, bài tập, giao bài, kết quả |
| Launcher (Tauri)   | Trainee, Instructor, TrainingManager      | `/launcher/update` (công khai), đăng nhập (`client=launcher`), `/client/version`, xin vé mở Unity |
| Unity              | như Launcher (mở bằng vé)                 | đổi vé lấy token, `/client/content`, `/client/exercises`, `/sessions/*` |

Nguồn nghiệp vụ: **baseline v7.0** chốt với GVHD 07/11/2026 — phiếu đăng ký v7.0, **SRS v7.0** (Report 3), **SDD v7.0**
(Report 4), **Use case v7.0** (49 UC, actor trừu tượng Simulator User) và **ERD v7.0** (Conceptual/Logical/Physical, 25 thực thể).
Bản sao trong repo: `docs/reports/` (PDF + text) và `docs/diagrams/`; bản gốc ở `AGVS_Material`. Mọi phiên vẫn bắt buộc thuộc một enrollment.

## 2. Công nghệ

| Mảng          | Dùng                                                             | Ghi chú                                                   |
| ------------- | ---------------------------------------------------------------- | --------------------------------------------------------- |
| Nền tảng      | .NET 10 (`global.json`), C# latest, `Nullable` bật               | `Directory.Build.props`: warning = lỗi                    |
| Web API       | ASP.NET Core Minimal API, nhóm endpoint theo module              | `/api/v1/...`                                             |
| Tài liệu API  | **`docs/api/openapi.yaml` (hợp đồng chuẩn, contract.5)** + `/openapi/v1.json` + Scalar | client sinh type TS / mock từ `docs/api/openapi.yaml` |
| CSDL nghiệp vụ| PostgreSQL 17 + EF Core 10 (Npgsql), tên snake_case              | migration trong `AGVS.DAL/Postgres/Migrations`            |
| Telemetry     | PostgreSQL (cột `jsonb`) — **không dùng MongoDB** (chốt 25/10)   | phiên + telemetry ghi trong 1 transaction                 |
| Xác thực      | JWT (access 15') + refresh token xoay vòng (lưu SHA-256)         | mật khẩu BCrypt                                           |
| Kiểm tra      | FluentValidation (ở BLL)                                         | luật dùng chung ở `Common/AccountRules` (BR-04, BR-05); validator con dùng `ChildRules`, không tạo `AbstractValidator` có tham số ctor (DI tự quét sẽ lỗi) |
| Excel         | ClosedXML (MIT, ở BLL)                                           | import/xuất file người dùng                               |
| PDF           | PDFsharp 6.2.4 (MIT, ở BLL) + font Be Vietnam Pro (OFL) nhúng    | xuất kết quả W-12; ghim `System.Security.Cryptography.Pkcs` 10.0.15 vì PDFsharp kéo bản 8.0.1 có lỗ hổng (NU1902/NU1903 là lỗi) |
| PDF giáo trình | PdfPig 0.1.16 (Apache-2.0, ở BLL) | `ManualPdfReader` đọc lần ban hành, ngày, bookmark, số trang in, khung tiêu đề, câu trích; **không tạo ảnh** (Duy 27/11) — lưu nguyên PDF ở `Manuals:Root` (volume `manuals-data`), chỉ phục vụ sau đăng nhập Portal, Web vẽ bằng pdf.js. Thay `tools/manuals` (PyMuPDF AGPL) đã xoá |
| Bộ nhớ đệm    | Microsoft.Extensions.Caching.Memory                               | bản xem trước import (30 phút)                            |
| Log           | Serilog → Console + Seq (`http://localhost:8081`)                |                                                           |
| Test          | xUnit (BLL dùng kho giả trong bộ nhớ)                            | test tích hợp (Testcontainers) thêm ở task sau            |
| Hạ tầng dev   | `docker-compose.yml`: postgres (cổng **5433**), minio, seq        |                                                           |
| Triển khai    | `Dockerfile` + `deploy/docker-compose.prod.yml` (postgres, api, nginx, seq) | VPS Hisoft: Hisoft giữ tên miền + HTTPS, chuyển về cổng 80; nginx tách 4 tên miền (`agvs-api` → API; `agvs` → landing page, `/portal…` + `/login` chuyển 301 sang `agvs-portal` (Portal tách khỏi landing, Duy 26/11); `agvs-portal` → cùng bản Web, `/` vào `/portal`; `build-web.sh` build Web với `VITE_SITE_URL` = `https://<SITE_DOMAIN>` và nén sẵn `.gz` cho `gzip_static` (nginx nén file tĩnh, không nén JSON của API); `agvs-launcher` → phần tải Launcher của landing), chặn gọi thẳng IP (`PROXY_ONLY`), cửa quản trị 127.0.0.1:8088 cho gói > 100 MB; test `deploy/nginx/test-nginx.sh` chạy trong CI; hướng dẫn `deploy/README.md` |

Thêm thư viện: phải có lý do, ghi vào bảng trên + nhật ký PROGRESS. Ưu tiên thư viện giấy phép MIT/Apache. **Không
dùng MediatR/AutoMapper bản thương mại** — handler là service thường, ánh xạ DTO viết tay.

## 3. Lệnh

```bash
docker compose up -d postgres              # CSDL cho máy dev (seq/minio: thêm tên service nếu cần)
dotnet run --project src/AGVS.API          # http://localhost:5000 → /scalar ; tự migrate + seed ở Development
dotnet build                               # 0 warning
dotnet test
dotnet format AGVS.slnx                    # sửa định dạng đầy đủ như CI: khoảng trắng + thứ tự using (pre-commit kiểm tra)
dotnet tool restore                        # lần đầu: cài dotnet-ef theo dotnet-tools.json
dotnet ef migrations add <Ten> -p src/AGVS.DAL -s src/AGVS.API -o Postgres/Migrations
git config core.hooksPath .githooks        # lần đầu: bật hook pre-commit / pre-push
```

Tài khoản demo (seed khi CSDL trống, máy dev và VPS demo): 5 tài khoản nhóm `AGVS.Admin`, `AGVS.CT-Duy` (Training Manager),
`AGVS.TM-Hoang` (Instructor), `AGVS.NQ-Lanh`, `AGVS.HNT-An` (Trainee) — `DemoTeam` trong `Modules/Seed/DevSeedService.cs`; mật khẩu
`Seed:DemoPassword` (`appsettings.Development.json`, VPS `SEED_DEMO_PASSWORD`). Kèm dữ liệu demo `DemoDataService` (`Seed:DemoData`,
mặc định bật): 5 khoá, 20 lớp, ~150 học viên, bài giao, bài tự soạn, phiên tập 12 tuần — gọi chính service nghiệp vụ với `DemoClock` lùi về quá khứ,
hạt giống ngẫu nhiên cố định; đường chạy mẫu `DemoTracks` lấy tuyến `ApronRoute` của scene Unity `Apron_TSN_Logic`. Đổi luật nghiệp vụ
mà seed demo hỏng thì sửa seed trong cùng PR. **Không dùng ở môi trường thật.**

Cấu hình: `appsettings.json` (mặc định, không chứa bí mật) + `appsettings.Development.json` (chỉ máy dev). Môi
trường thật đặt bằng biến môi trường: `ConnectionStrings__Postgres`, `Jwt__SigningKey` (≥ 32 ký tự),
`Cors__Origins__0`…; tạo Administrator đầu tiên bằng `Bootstrap__AdminPassword` (chỉ khi chưa có admin, phải đổi mật khẩu lần đầu); sau reverse proxy đặt `ReverseProxy__KnownNetworks__0` (CIDR mạng của proxy) để đọc IP thật từ `X-Forwarded-For`. Triển khai: `deploy/README.md`.

## 4. Kiến trúc 3 lớp

```
src/
├─ AGVS.API/            # LỚP TRÌNH BÀY — HTTP, không có nghiệp vụ
│  ├─ Endpoints/        #   <Module>Endpoints.cs: route → gọi service BLL → trả DTO
│  ├─ Middleware/       #   ExceptionMiddleware: mọi lỗi → { code, message, details[] }
│  ├─ Auth/             #   JWT, Policies (Admin/Manager/Instructor/Trainee), GetUserId()
│  ├─ OpenApi/          #   transformer cho tài liệu OpenAPI
│  └─ Program.cs        #   DI, pipeline, CORS, rate limit, health
├─ AGVS.BLL/            # LỚP NGHIỆP VỤ
│  ├─ Common/           #   AppException, ErrorCodes, ValidationExtensions
│  ├─ Modules/<Tên>/    #   mỗi module: Dtos/, Validators/, <Tên>Service.cs (+ interface)
│  └─ BllServiceCollection.cs  # AddBll(): đăng ký BLL + gọi AddDal()
└─ AGVS.DAL/            # LỚP TRUY CẬP DỮ LIỆU
   ├─ Entities/         #   1 entity / file; Enums.cs
   ├─ Postgres/         #   AgvsDbContext, Configurations/, Migrations/, ReferenceData (xe, kịch bản)
   ├─ Repositories/     #   Interfaces.cs (BLL dùng) + Repositories.cs (internal)
   └─ DalServiceCollection.cs
tests/AGVS.BLL.Tests/   # test service BLL với kho giả
```

**Quy tắc phụ thuộc** (project reference ép một phần, phần còn lại review):

```
API ──▶ BLL ──▶ DAL
 ╳ API không dùng DbContext, repository (được dùng enum trong DAL.Entities)
 ╳ BLL không dùng HttpContext / IResult / status code — ném AppException(code, message, kind)
 ╳ Endpoint không trả Entity — luôn qua DTO của BLL
 ╳ Repository chỉ truy vấn/ghi, không chứa quy tắc nghiệp vụ; SaveChanges qua IUnitOfWork ở cuối service
```

Thêm một module mới (vd. `Exercises`):

1. DAL: entity (nếu chưa có) + `IEntityTypeConfiguration` + interface/cài đặt repository + đăng ký trong
   `DalServiceCollection` + migration.
2. BLL: `Modules/Exercises/{Dtos,Validators}/` + `ExerciseService` (+ interface) + đăng ký trong `BllServiceCollection`.
3. API: `Endpoints/ExerciseEndpoints.cs` với `.RequireAuthorization(Policies.Instructor)`, `.Produces<...>()`, gọi
   trong `Program.cs`.
4. Test BLL cho quy tắc nghiệp vụ chính.

## 5. Quy ước code

- Định danh tiếng Anh; **comment tiếng Việt ở chỗ dễ sai / có lý do không hiển nhiên**; message lỗi tiếng Việt.
- Async toàn bộ, nhận `CancellationToken ct` và truyền xuống.
- Primary constructor cho DI; class không kế thừa thì `sealed`; repository/cấu hình EF để `internal`.
- DTO là `record`; ánh xạ entity → DTO viết tay (hàm `ToXxxDto`) trong service.
- Thời gian luôn `DateTimeOffset` UTC, lấy qua `TimeProvider` (test được), không `DateTime.Now`.
- Khoá chính `Guid` v7 (`Guid.CreateVersion7()`). Enum lưu dạng chữ trong CSDL và JSON.
- Tên đăng nhập (Duy 27/11): dạng `AGVS.<chữ đầu họ và đệm>-<Tên>` do `Common/UsernameGenerator` sinh (P-06 gợi ý qua
  `GET /users/username-suggestion`, import để trống cột userName thì tự sinh; trùng thêm số `AGVS.CT-Duy2`). Luật BR-04: 4–32 ký tự
  chữ không dấu, số, `.`, `_`, `-`. **Lưu đúng chữ hoa**, so sánh / đăng nhập không phân biệt hoa thường: tra cứu bằng
  `lower(username)` (index duy nhất `ix_users_username_lower`, migration `UsernameKeepsCase`), tập tên trong C# dùng
  `StringComparer.OrdinalIgnoreCase`; khoá so sánh `AccountRules.UsernameKey`.
- Định dạng theo `.editorconfig` (LF, dòng trống cuối file); `dotnet format AGVS.slnx` (đầy đủ, không chỉ `whitespace`: CI kiểm tra cả thứ tự `using`) trước khi commit.

## 6. API & hợp đồng với client

- **Hợp đồng chuẩn: [`docs/api/openapi.yaml`](../docs/api/openapi.yaml)** (task 0.3, design-first). Endpoint mới
  phải có trong file đó trước; `/openapi/v1.json` sinh từ code phải khớp đường dẫn, field, mã lỗi.
- Đường dẫn `/api/v1/<module>`; JSON camelCase; enum dạng `UPPER_SNAKE` (vai trò `ADMIN`, `TRAINING_MANAGER`,
  `INSTRUCTOR`, `TRAINEE`). Lỗi nghiệp vụ → HTTP 422 với mã trong `BusinessErrorCode` của openapi.yaml: BLL ném `AppException(code, msg, AppErrorKind.BusinessRule)`. Đọc danh mục (PORTAL_ACCESS) dùng `Policies.Portal` (Admin + Training Manager + Instructor), sửa danh mục `Policies.Manager`. Enum trong query string (UPPER_SNAKE) đọc bằng `QueryEnum.Parse<T>`, không để binder mặc định (sẽ lỗi). Mọi thay đổi dữ liệu ghi audit qua `IAuditTrail.Record` trước `SaveChanges` (cùng giao dịch); sửa có `rowVersion` thì so với `RowVersion` trước khi sửa, `ConcurrencyConflictException` → 409 `CONCURRENT_EDIT`.
- **Lỗi chuẩn** (giống Web/Launcher đang đọc): `{ "code": "...", "message": "...", "details": [{ "field", "message" }] }`.

| Mã                       | HTTP | Khi nào                                               |
| ------------------------ | ---- | ----------------------------------------------------- |
| `VALIDATION_FAILED`      | 400  | dữ liệu sai (details liệt kê từng field)              |
| `AUTH_INVALID`           | 401  | sai tên đăng nhập hoặc mật khẩu                       |
| `AUTH_REQUIRED`          | 401  | thiếu/hết hạn access token                            |
| `AUTH_REFRESH_INVALID`   | 401  | refresh token sai, hết hạn hoặc đã dùng               |
| `AUTH_TICKET_INVALID`    | 401  | vé mở Unity sai / hết hạn / đã dùng                   |
| `AUTH_SESSION_REPLACED`  | 401  | phiên Launcher bị thay do đăng nhập máy khác (BR-43)  |
| `AUTH_ROLE_NOT_ALLOWED`  | 403  | Launcher = Admin, hoặc Portal = Trainee               |
| `AUTH_ACCOUNT_DISABLED`  | 403  | tài khoản bị vô hiệu                                  |
| `AUTH_ACCOUNT_LOCKED`    | 403  | sai 5 lần / 15' → khoá 15' (BR-01)                    |
| `PASSWORD_CHANGE_REQUIRED` | 403 | tài khoản `mustChangePassword` gọi API khác ngoài `GET /me`, `PUT /me/password`, refresh, logout (BR-05) |
| `FORBIDDEN`              | 403  | không đủ quyền với endpoint                           |
| `NOT_FOUND`              | 404  |                                                       |
| `DUPLICATE`              | 409  | trùng tên / mã / email                                |
| `CONCURRENT_EDIT`        | 409  | `rowVersion` lệch (người khác đã sửa)                 |
| `RATE_LIMITED`           | 429  | quá giới hạn theo IP: đăng nhập 60/phút, đổi vé 120/phút (`RateLimit:*`) |
| `INTERNAL_ERROR`         | 500  | lỗi lạ (chi tiết chỉ trong log)                       |

- Mỗi endpoint khai báo `.WithSummary(...)` + `.Produces<T>()` + `.Produces<ErrorResponse>(status)` để
  `/openapi/v1.json` đầy đủ và khớp `docs/api/openapi.yaml` (client sinh type từ file yaml đó).
- Phân trang chuẩn (khi làm danh sách): `?page=&pageSize=&sort=&q=` → `{ items, total, page, pageSize }`.

## 7. Xác thực & bảo mật

- Đăng nhập `POST /auth/login { username, password, client }`; `client` = `launcher` (Trainee, Instructor,
  TrainingManager — CLIENT_ACCESS) | `portal` (Admin/TrainingManager/Instructor). Phiên tối đa 8h (BR-02). Trả `{ accessToken, expiresIn, refreshToken, user }`.
- **Refresh token theo client:** Portal → cookie `agvs_rt` (HttpOnly, Secure, SameSite=Strict, Path=/api/v1/auth),
  body trả `refreshToken = null`; Web + API cùng tên miền (API dưới `/api`). Launcher → trong body, chỉ lưu khi
  `rememberMe` (BR-44). **Một phiên Launcher / tài khoản** (BR-43): đăng nhập Launcher mới thu hồi refresh token
  `launcher` cũ + token Unity của phiên đó → 401 `AUTH_SESSION_REPLACED`. Khoá tài khoản đếm chung Portal + Launcher.
  Không có tự khôi phục mật khẩu — Admin cấp mật khẩu tạm (72 giờ, quá hạn → `AUTH_INVALID`). Trước khi đổi mật khẩu tạm, middleware `PasswordChangeGate` (sau `UseAuthentication`, cờ do `ValidateAccessAsync` trả trong `AccessCheck`) chặn mọi API khác bằng 403 `PASSWORD_CHANGE_REQUIRED`, kể cả xin vé mở Unity.
- Access token JWT 15 phút, claim: `sub`, `unique_name`, `name`, `role`, `client`, `sid` (phiên đăng nhập). Mỗi request
  `OnTokenValidated` gọi `IAuthService.ValidateAccessAsync`: tài khoản còn ACTIVE, `iat` ≥ `users.token_valid_after`,
  client launcher/simulator thì `sid` = `users.launcher_session_id` (lệch → 401 `AUTH_SESSION_REPLACED`); client portal thì phiên `sid`
  còn refresh token chưa thu hồi, chưa hết hạn (đăng xuất → access token hết dùng ngay, SR-29; lệch → 401 `AUTH_REQUIRED`).
  Refresh token mang `session_id` + `session_started_at`, không gia hạn quá 8 giờ (`Jwt:SessionHours`). Phân quyền bằng `Policies`.
- Refresh token: chuỗi ngẫu nhiên 64 byte, CSDL chỉ lưu SHA-256. Mỗi lần refresh → token mới, token cũ thu hồi.
  **Gửi lại token đã bị thay → thu hồi mọi phiên của người dùng** (dấu hiệu bị đánh cắp).
- Sai tên đăng nhập và sai mật khẩu trả cùng một lỗi, cùng thời gian xử lý (không dò được tài khoản).
- Bí mật không commit: `Jwt:SigningKey`, chuỗi kết nối thật. `appsettings.Development.json` chỉ có giá trị dev.
- Launcher → Unity (không truyền token qua dòng lệnh): vé dùng một lần `POST /auth/launch-ticket` → Unity `POST /auth/exchange-ticket`
  (bảng `launch_tickets`, 60 giây, client `simulator` dùng chung `sid` với phiên Launcher).

## 8. Dữ liệu

- **Chỉ dùng PostgreSQL** (chốt 25/10/2026): không MongoDB. Dữ liệu dày/đổi dạng để ở cột `jsonb`.
- Bảng đích = 25 thực thể của ERD v7.0 (`docs/diagrams/erd/AGVS_Physical_ERD_v7.0`) + bảng kỹ thuật `refresh_tokens`, `launch_tickets`,
  `session_telemetry`. Không có `system_settings`: ngưỡng đạt, giới hạn thời gian, dung sai quá tốc là các dòng `PASS_THRESHOLD`, `TIME_LIMIT_MIN`, `OVERSPEED_TOLERANCE_SEC` của `score_rules`. Physical ERD hiện hành là **v7.0** (cùng nội dung bảng với bản v2 trước đó). **CSDL đã đủ 28 bảng theo ERD v7.0** (migration `AlignPhysicalErdV7`, task BE-01 / G-01): entity ở `Entities/` (`Vehicle.cs`, `Scenario.cs`, `Exercise.cs`, `Training.cs`), cấu hình ở `Configurations/TrainingConfigurations.cs`. Quy ước: cột jsonb là `string` trong C# (service tự (de)serialize bằng System.Text.Json); bảng không có `created_at` kế thừa `Entity` (chỉ Id), bảng có thì kế thừa `BaseEntity`; `training_sessions.session_id` do client sinh (`ValueGeneratedNever`); `client_releases.release_notes` là text, trong code là `List<string>` (mỗi ý một dòng). Lệch ERD có chủ ý: `scenarios.code`, `exercises.code` là varchar(32) vì mã mới `S07-F16D-PushbackA320`, `EX03-F16D-PushbackHoanChinh` dài hơn varchar(8)/(16) của ERD. Đã xoá `scoring_parameters`, `assignments`, `attempts`, `users.class_id`, enum `TrainingMode` (migration `DropLegacyTablesAddTempPassword`).
- **Bài tập (SRS v7.0)**: Exercise **không lưu xe** (xe = xe của scenario các stage, mọi stage cùng xe — BR-37);
  Exercise Version **không có thời tiết mặc định** (mỗi stage bắt buộc `start_weather_preset_id`); `purpose`
  LEARN (27 bài học, mỗi scenario 1 bài 1 stage) · PRACTICE (10 bài luyện tập) · CUSTOM. Bài LEARN/PRACTICE seed sẵn,
  PUBLISHED, chỉ đọc.
- **Ai thấy bài nào (Duy 28/11)**: Training Manager thấy mọi bài; Instructor thấy bài của mình và bài người khác đã đăng (PUBLISHED, gồm bài định sẵn).
- **Vòng đời Exercise Version (BR-19, SDD §6.1)**: DRAFT → PENDING (nộp; tác giả là Training Manager → READY ngay);
  PENDING → READY (duyệt) hoặc RETURNED (trả lại); READY ⇄ PUBLISHED (Training Manager publish / withdraw, UC-49);
  READY hoặc PUBLISHED → RETIRED. READY và PUBLISHED đều giao được cho lớp; PUBLISHED thì mọi học viên luyện được
  không cần vào lớp (enrollment PRACTICE).
- **Code bài tập (G-02, BE-08)**: `Modules/Exercises/ExerciseService`. Mã bài tự tạo `EX-0001`…; stage lưu `start_condition`, `fault_trigger`, `weather_change_trigger`, `completion_conditions` dạng JSON của hợp đồng (enum UPPER_SNAKE); `evaluation_rules.score_rule_id` = dòng score_rules của `mistakeType`; duyệt xong đặt `exercises.current_version_id`.
- **Tuỳ chọn bài giao (Duy 28/11, contract.34)**: `class_exercises.max_attempts` (1 – 20, null = không giới hạn), `scoring_method` (Best / Latest / Average / First), `allow_late` — lệch ERD có chủ ý. Điểm / kết quả theo bài giao luôn tính qua `AttemptStats.Of(attempts, assignment)` (không tự lấy điểm cao nhất); bắt đầu phiên ASSIGNED chặn `ATTEMPTS_EXHAUSTED`, `ASSIGNMENT_OVERDUE`.
- **Khoá học (BE-COURSES, hội đồng 12/12, contract.53)**: bảng `courses` (lệch ERD v7.0 có chủ ý) — mã duy nhất chữ hoa, tên duy nhất không phân biệt hoa thường, ngày bắt đầu / kết thúc, ACTIVE / ENDED. Chỉ Training Manager tạo / sửa / kết thúc / mở lại (`Modules/Courses/CourseService`, Policies.Manager); giảng viên đọc danh sách để chọn khoá khi tạo lớp. `classes.course_id` bắt buộc (mặc định cột = "Khoá chung" `ReferenceData.DefaultCourseId`, mã CHUNG không đổi được — lớp tạo trước khi có khoá học gom vào đây); tạo lớp thiếu khoá → 400 `courseId`, khoá ENDED → 422 `INVALID_STATE`; sửa lớp bỏ trống `courseId` = giữ khoá. Khoá có lớp cả F4D lẫn F16D; giảng viên vẫn giao bài theo lớp. Báo cáo khoá `GET /courses/{id}/report` cộng ma trận tiến độ từng lớp (`ResultService.GetClassProgressAsync`), giảng viên chỉ thấy lớp của mình. Seed demo (Duy 21/12) tạo 5 khoá: K15, K16 đã kết thúc (lớp lưu trữ), K17, K18 đang học, K19 sắp mở (lớp PLANNED, chưa giao bài) — 20 lớp, ~150 học viên, 12 tuần.
- **Tên gọi và chữ bộ phận (Duy 15/12, contract.55)**: câu cho người dùng gọi "Xe" / "Thiết bị" qua `VehicleRules.NounOf`, nói cả hai thì "xe và thiết bị", không dùng "phương tiện". Vị trí, chức năng của bộ phận kiểm ở `VehicleRules.EnsureTexts` (bản nháp để trống được), không đặt `NotEmpty` trong validator.
- **Phương tiện tự thêm (BE-VEHICLE-CRUD, hội đồng 12/12, contract.54)**: bảng `vehicle_types`, `vehicle_models`, `action_types`, `component_actions`, `action_steps`, `step_motions` + cột `vehicles.type_id / model_source / current_model_id`, `vehicle_components.parent_id / nodes` (lệch ERD v7.0 có chủ ý). Thêm loại, phương tiện, bộ phận con, hoạt động, tham số là thêm dữ liệu, **không đổi schema**; chỉ kiểu chuyển động hoàn toàn mới mới cần code (thêm dòng `action_types` với `param_schema` + code Web, Unity, đặt `min_client_version`). `ModelSource.BuiltIn` = 5 phương tiện có prefab trong Unity (model, hoạt động chưa sửa được trên Portal); `Uploaded` = Training Manager tạo, chỉ Tìm hiểu xe, `category = Custom`, không kịch bản, không tính LAST_ACTIVE_VEHICLE. Vòng đời DRAFT → ACTIVE ⇄ RETIRED (`VehicleStatus`, khác `CatalogStatus`); Training Manager tự đưa vào sử dụng; DRAFT chỉ Training Manager thấy và không vào `/client/content`. Đang ACTIVE thì mọi lần sửa phải giữ nó mở được (`VehicleRules.EnsureStillUsable` → 422 `VEHICLE_INCOMPLETE`). Cây tối đa 3 cấp, một mảnh chỉ thuộc một bộ phận, `highlight_key` máy chủ sinh và không đổi (Unity lưu tiến độ theo khoá). Trục / tâm / góc nhìn lưu theo hệ toạ độ của GLB (mét, Y lên, +Z đầu xe), Unity tự đảo X. File GLB kiểm bằng `GlbReader` (không thư viện 3D): GLB 2.0, ≤ 50 MB, ≤ 400.000 tam giác, ảnh PNG / JPEG ≤ 2048, Draco được, WebP / KTX2 / Meshopt không (glTFast không đọc); lưu ở `VehicleModels:Root` (volume `vehicle-models-data`). Gói Unity: `customVehicles` riêng, tham số thành danh sách có kiểu (`MotionParams.ForClient`). **Clip trạng thái (Duy 16/12, contract.58)**: model mới theo quy ước có node `P_<mã>` (mã `[a-z0-9_]{2,32}`, `extras.agvs` kind / name / axis / color) và clip trùng mã; `GlbReader.Parts` kiểm khi tải lên, lưu `vehicle_models.parts`; "Lấy cấu trúc" (`ExtractStructureAsync`) khớp bộ phận theo mã, ghi `vehicle_components.rig`, giữ chữ, thêm hoạt động nháp (bộ phận có clip: **một** hoạt động hai bước STATE 100 rồi 0, "Mở và đóng …" — Duy 18/12; lấy lại cấu trúc thì thay cặp "Mở / Đóng" nháp của bản trước). Bộ phận mới lấy từ model **ẩn sẵn** với học viên (RETIRED, contract.61, Duy 18/12): bộ phận đang ẩn (kể cả do cha ẩn) không bắt vị trí / chức năng (`EnsureTexts` nhận bộ phận), bật con thì bật luôn các cấp cha (`SetComponentStatusAsync`), xe cần ít nhất một bộ phận đang hiện. **Bộ phận nhóm** (không mảnh riêng, có bộ phận con — `VehicleRules.IsGroup`, Hoàng 19/12): học viên tương tác với bộ phận con nên nhóm không bắt vị trí / chức năng; Unity không vẽ chấm, không tính tiến độ cho nhóm. **Đọc thử model** (contract.62, Duy 18/12): `POST /vehicles/models/inspect` chạy `GlbReader` như lúc tải lên nhưng không lưu, lỗi file trả trong `errors` (200, không 500); `GlbReader.Read` bắt mọi exception khi đọc JSON / BIN thành "File GLB bị hỏng". **Chấm ở Tìm hiểu xe** (contract.63, Duy 18/12): `vehicle_components.anchor` (jsonb [x, y, z] hệ GLB, lệch ERD có chủ ý) đặt bằng `PUT …/components/{id}/anchor` (null = Unity tự tính như cũ), máy chủ chỉ kiểm điểm nằm trong hộp bao model (nới 0,5 m); gói Unity gửi `hasAnchor` + `anchor`. Xe / thiết bị có sẵn cũng đặt chấm được (contract.64, Duy 18/12): hộp bao lấy từ `Modules/Vehicles/BuiltInModels` (số Unity xuất bằng AGVS ▸ Portal ▸ Xuất model 5 xe có sẵn cho Web — đổi cảnh Tìm hiểu thì chép lại), chấm đi trong `anchor` của bộ phận ở `vehicles` / `equipment` của `/client/content`; Unity đặt một chấm ở đó thay điểm neo của danh mục. Kiểu `STATE` đưa bộ phận về 0 – 100 % của clip; máy chủ ghi kèm `params.clip` để `VehicleRules.ClipOf` dùng chung đường CLIP. HIGHLIGHT, LABEL là kiểu cũ (`ActionType.selectable` = false): không cho chọn, dữ liệu cũ vẫn đọc / phát. **Thùng rác (Duy 17/12, contract.59)**: phương tiện tự thêm đang RETIRED chuyển vào thùng rác (`vehicles.deleted_at`, giữ mọi dữ liệu), khôi phục vẫn RETIRED; phương tiện có sẵn không xoá. Xoá vĩnh viễn (contract.60, `PurgeAsync`) chỉ từ thùng rác, dùng chung đường xoá bản nháp (`RemoveAsync`). Truy vấn danh sách phương tiện mới phải bỏ `deleted_at != null` (repository `ListVehiclesAsync` đã bỏ sẵn); thao tác làm phương tiện dùng lại phải gọi `VehicleRules.EnsureNotTrashed`.
- **Lớp và giao bài (G-03)**: `Modules/Classes/{ClassService, AssignmentService}`. Mã lớp 6 ký tự (bỏ 0, O, 1, I), lưu chữ hoa, so không phân biệt hoa thường; mọi lỗi mã (sai dạng, không có, đóng, archive) là `CLASS_CODE_INVALID`. Giao bài lấy `ExerciseService.CurrentApproved`; enrollment ASSIGNED dùng chung theo khoá (người, phiên bản, loại) nên giao lại / giao qua lớp khác không nhân đôi. Quyền theo chủ lớp ở `ClassSupport.EnsureCanManage` (BR-12).
- **Chấm điểm (G-04)**: `Modules/Sessions/SessionScorer` là hàm thuần, Backend không tin điểm / điểm trừ client gửi, mức độ của client chỉ được nâng (lỗi chí mạng từng lần của bài học Unity), không hạ; điểm trừ lấy từ `evaluation_rules` của stage (`ruleIndex` đúng loại lỗi thì tin, lệch thì tìm quy tắc cùng loại, không có thì `score_rules`). Phiên bị job đóng do mất heartbeat có `end_reason = HEARTBEAT_LOST`; bản ghi nộp sau thay kết quả và không tính lượt hai lần. Policy `Policies.Client` (CLIENT_ACCESS): mọi vai trò trừ Admin.
- **Quy tắc chấm theo kịch bản (BE-RULES)**: cột `scenarios.rule_options` (jsonb, lệch ERD có chủ ý) = danh sách `{ ruleKey, requirement: REQUIRED|OPTIONAL|CONDITIONAL, condition: null|NIGHT_OR_WEATHER|FAULT }`, sinh từ bảng `ReferenceData.ScenarioRules.cs` (bảng lấy từ loại lỗi mà bài học Unity thật sự ghi — rà bằng `tools/scenario-rules/scan.cjs`, chia bắt buộc / tuỳ chọn do người duyệt). LIGHTS chỉ khi stage ban đêm / mưa / sương (kể cả đổi thời tiết giữa stage), EMERGENCY_TIMEOUT chỉ khi stage có sự cố, TIME_LIMIT luôn được. Soạn bài: quy tắc MISTAKE ngoài bảng → 400 `stages[i].rules[j].mistakeType`; thiếu quy tắc bắt buộc → `EXERCISE_INCOMPLETE` khi nộp. Mẫu quy tắc (sự kiện, cách phát hiện, mức, lời nhắc) ở `Modules/Exercises/RuleTemplates`. Bài định sẵn: lúc khởi động `ContentSeedService.SyncRulesAsync` so tập quy tắc (loại lỗi + điểm trừ) từng stage với bảng, lệch thì tạo phiên bản mới (nháp → nộp → đăng) — đổi bảng thì lần khởi động sau các bài định sẵn lên phiên bản mới. **Điểm trừ riêng theo kịch bản (BE-PENALTY)**: `rule_options[].penalty` (không có = mặc định score_rules; bằng mặc định thì không lưu riêng), sửa bằng `PUT /scenarios/{id}/rule-penalties` (`Seed/ScenarioPenaltyService`: lưu qua `CatalogService.UpdateRulePenaltiesAsync` rồi chạy `ContentSeedService.SeedAsync` để bài định sẵn dùng kịch bản lên phiên bản mới ngay — tách service vì ContentSeedService phụ thuộc CatalogService); bài soạn mới lấy điểm trừ này làm mặc định.
- **Bài liền mạch (GĐ2, Duy 28/11, contract.35)**: `scenarios.state_variants` (jsonb, lệch ERD có chủ ý) = trạng thái đầu / cuối theo nhánh của mỗi kịch bản (mã chỗ đỗ dùng chung + toạ độ, người học, máy, điện, phanh tay, số, móc, chèn, bánh đỡ cần kéo), sinh từ bảng `ScenarioStates` của Unity (bản chốt) bằng `tools/scenario-states/gen.cjs` → `ReferenceData.ScenarioStates.cs` (không sửa tay; Unity đổi thì xuất lại JSON, chạy lại công cụ, thêm migration). `exercise_stages.branch` (varchar(48), lệch ERD có chủ ý) = nhánh tác giả chọn, phải là một `branch` của kịch bản → 400 `stages[i].branch`; null = Unity chọn. `Exercises/StageContinuity` (hàm thuần) so cuối giai đoạn trước với đầu giai đoạn sau, chọn nhánh cho cả chuỗi cùng lúc (ít lệch nhất), trả `ExerciseVersion.continuity` / `validate.continuity` — **chỉ cảnh báo**, không chặn lưu / nộp (Unity tự chuyển cảnh khi không khớp). Cùng mã chỗ đỗ mới coi là cùng chỗ. GĐ4 (contract.36): `session_stages.entry` (CONTINUED / AUTO_TRANSITION, lệch ERD có chủ ý) Unity gửi khi nộp phiên, trả ở `SessionDetail.stages[].entry`; bài luyện tập định sẵn ghi rõ `branch` cho kịch bản nhiều cách làm (`ContentSeedService.Practices`, đồng bộ lúc khởi động như quy tắc chấm — đổi kịch bản, sự cố hay nhánh của giai đoạn thì bài lên phiên bản mới; GĐ6 28/11: 10 bài định sẵn liền mạch mọi cặp, test `Ca_10_bai_dinh_san_lien_mach_moi_cap_giai_doan`), test `ContentSeedBranchTests`.
- **Mức độ lỗi (BE-SEVERITY, Duy 25/11)**: 5 mức `Minor` Nhẹ 0–5 · `Major` Nặng 6–10 · `Severe` Rất nặng 11–30 · `Serious` Nghiêm trọng ≥ 31 (vẫn làm tiếp) · `Critical` Nguy hiểm (loại lỗi `critical` của score_rules, va chạm tàu bay / người — đánh rớt bài). Mức của quy tắc do máy chủ suy từ điểm trừ khi lưu bài (`Exercises/SeverityScale`), không nhận mức client gửi; chỉ `Critical` làm phiên FAILED. Tên enum ≤ 8 ký tự vì cột `severity` varchar(8).
- **Trọng số chấm điểm (BE-WEIGHTS, hội đồng 12/12, contract.52)**: bảng `scoring_weights` (lệch ERD có chủ ý) = hệ số nhóm lỗi (`score_rules.group_key`: SAFETY / PROCEDURE / DRIVING / TIME, `MistakeGroups.Of`) + dòng STAGE (trọng số giai đoạn mặc định + khoảng). Training Manager chỉnh ở `PUT /score-rules` (`groups`, `stageWeight`); người soạn chọn `stages[i].weight` trong khoảng. Phiên bản bài chụp hệ số nhóm lúc lưu (`exercise_versions.group_weights`) — bài đã duyệt / đang giao không đổi luật (BR-20); đổi hệ số thì bài định sẵn lên phiên bản mới ngay. Chấm: điểm trừ thật = điểm trừ × hệ số nhóm (`WeightMath.Weighted`), điểm bài = trung bình có trọng số giai đoạn; mức độ quy tắc tính từ điểm trừ thật. Loại lỗi mới phải có nhóm trong `MistakeGroups.Of` (mặc định An toàn).
- **Thời gian ước tính (BE-TIME, Duy 07/12, contract.40)**: `scenarios.estimated_minutes` (lệch ERD có chủ ý) = thời gian làm xong kịch bản, gồm xử lý sự cố; thời gian của giai đoạn = thời gian của kịch bản, `exercise_versions.time_limit_min` không nhỏ hơn tổng các giai đoạn (422 `OUT_OF_RANGE`). Giai đoạn quá giờ: Unity ghi `STAGE_OVERTIME` (score_rules, mặc định 10 Nặng, gắn được mọi giai đoạn như TIME_LIMIT), làm tiếp; cả bài quá giờ: Unity dừng, ghi TIME_LIMIT. Số phút seed ở `ReferenceData.ScenarioMinutes` — kịch bản mới phải thêm số (test `Moi_kich_ban_co_thoi_gian_uoc_tinh…`). Thời gian thật (contract.41): `session_stages.started_at_sec`, `duration_sec` do Unity gửi khi nộp phiên, `training_sessions.elapsed_sec` từ heartbeat (lệch ERD có chủ ý); Web so với `estimatedMinutes`.
- **Loại lỗi Nguy hiểm riêng (BE-CRITICAL-TYPES, Duy 09/12, contract.45)**: 7 score_rules critical 100 / 100 / 100 (`TOW_ANGLE_LIMIT`, `CHAIN_JACKKNIFE`, `UNDER_AIRCRAFT`, `HITCH_PIN_MISSING`, `STOP_POSITION_FAIL`, `LEAVE_SEAT_RUNNING`, `UNSAFE_OPERATION`) — Unity ghi lỗi thường ở mức Nghiêm trọng thì gửi mã riêng (`MistakeTypes.Resolve`), bắt buộc trong rule_options của kịch bản Unity có thể ghi; `ReferenceData.AlwaysCriticalRules` không bỏ cờ critical được. Đổi rule_options của kịch bản đã có: SQL nối mục (UpdateData của EF ghi đè cả cột, mất điểm trừ riêng).
- **Ra ngoài khu vực hoạt động (BE-OUT-OF-BOUNDS, Thái An 08/12, contract.42)**: score_rules `OUT_OF_BOUNDS` (100, min = max = 100, chí mạng). Unity tự ghi khi người học / xe ở ngoài khu vực hoạt động của sân đỗ quá 10 giây (bài kết thúc), ở mọi bài lái, không cần gắn vào giai đoạn: chấm theo mặc định score_rules → giai đoạn 0 điểm, phiên FAILED. Thêm loại lỗi mới: score_rules + migration + enum `MistakeType` trong openapi (Backend từ chối phiên có loại lỗi lạ).
- **Nội dung cho Unity (BE-09)**: `Modules/Client/ClientContentService`. `contentVersion` = hash nội dung (`c-` + 16 hex), không dùng thời gian, nên thêm dữ liệu mới vào gói phải nằm trong phần được hash; bài chỉ giao cho client khi mọi kịch bản của nó còn ACTIVE trong gói.
- **Kết quả (BE-10)**: `Modules/Results/{ResultService, DashboardService, ResultFileWriter}`, truy vấn ở `IResultRepository`. Phạm vi BR-11: học viên xem phiên của mình, giảng viên xem học viên các lớp mình (`IsInInstructorClassAsync`), Training Manager xem tất cả; W-12 gồm hai loại dòng (Duy 26/11): học viên × bài giao của lớp (enrollment ASSIGNED, bỏ bài giao CANCELLED) và học viên × bài tự luyện ngoài lớp (enrollment LEARN / PRACTICE đã làm, `className` null; Training Manager; giảng viên không thấy dòng tự luyện và chỉ xem phiên bài giao của lớp mình — Duy 27/11); `source` = CLASS / SELF lọc nguồn, lọc `classId` thì chỉ bài giao; mỗi dòng có `lastSessionId` để mở W-13. Nhận xét phiên (`CommentAsync`) chỉ cho phiên ASSIGNED và chỉ người đã giao bài đó cho lớp của học viên (`IsAssignedByAsync`, Duy 27/11); `SessionDetailDto.CanComment` báo cho Web. Dashboard và `/sessions/in-progress` chỉ đếm phiên của học viên (bỏ phiên trình diễn / chạy thử của giảng viên). CSV dùng chung `Common/CsvText` (BOM, CRLF, chặn công thức Excel). Cột `training_sessions.current_stage` (lệch ERD có chủ ý) lưu giai đoạn từ heartbeat cho W-12. Cột `training_sessions.commented_by_id`, `commented_at` (lệch ERD có chủ ý, Duy 28/11) lưu người viết nhận xét; chi tiết phiên bài giao có `className` = lớp của bài giao của phiên. **Phiên bài giao gắn bài giao** (`training_sessions.class_exercise_id`, lệch ERD có chủ ý, Duy 28/11): enrollment ASSIGNED dùng chung giữa các lớp, nên mọi số liệu theo lớp (W-11, W-12, `/client/exercises` — mỗi bài giao một dòng) lấy lượt qua `AttemptStats.For(attempts, assignment)`: phiên gắn đúng bài giao, phiên cũ chưa gắn thì tính từ lúc giao.
- **Phiên tập**: "attempt" đổi thành **training session** (`/sessions/...`, `sessionId` do client sinh). **Mọi phiên
  đều thuộc một Exercise Enrollment** (loại LEARN, PRACTICE, ASSIGNED, TEST_RUN, DEMO) và **đều được chấm điểm**;
  IN_PROGRESS + heartbeat 30 giây, quá 10 phút không heartbeat → ABORTED (BR-41).
- Telemetry: bảng `session_telemetry(session_id, sequence, samples jsonb)`, khoá chính `(session_id, sequence)` để gửi
  lại không nhân đôi; lô lưu riêng khi đến. Nộp phiên (BR-18a): phiên + giai đoạn + bước + vi phạm + enrollment trong **một transaction**.
- Audit log: bảng `audit_logs` (cột `detail jsonb`, index `(at, user_id, action)`). `IAuditTrail.Record` tự xoá thuộc tính tên chứa password / token / secret / hash / signature khỏi detail (BR-05); xem và xuất CSV ở `Modules/Audit/AuditLogService` (mặc định 7 ngày, tối đa 12 tháng, xuất tối đa 50.000 dòng).
- **Backend là bên chấm điểm chính thức** (BR-17): Unity tự tính điểm tạm để báo ngay, nhưng `training_sessions.score`
  do Backend tính lại từ violation events theo evaluation rules của từng stage (điểm stage = 100 − điểm trừ; điểm bài =
  trung bình **mọi** stage của bài, stage chưa làm tính 0; có lỗi CRITICAL (Nguy hiểm) ở bất kỳ stage nào thì điểm bài = 0 — Lanh 08/12,
  Unity tính giống hệt; stage 0 điểm vì trừ nhiều mà không có lỗi Nguy hiểm vẫn tính bình thường; lượt học giữ trung bình stage đã làm;
  PASSED khi đủ điều kiện hoàn thành, ≥ ngưỡng đạt và không có lỗi CRITICAL). Điểm cao nhất của enrollment = điểm cao nhất của một phiên.
- Xe + kịch bản là dữ liệu tham chiếu đi theo migration (`ReferenceData.cs`, Id cố định): **19 kịch bản chính thức**
  S01-F4D-…S10-F4D-… (F4D), S01-F16D-…S09-F16D-… (F16D) — SRS Table 26; **cộng kịch bản nối** (GĐ5 bài liền mạch, Duy 28/11) để hai kịch bản có sẵn ghép liền: #20 `S10-F16D-LapCanTaiBai` (cuối S02-F16D → đầu S05-F16D ĐI), #21 `S11-F16D-ChuyenCanMocTruoc` (cuối S05-F16D ĐI → đầu S06-F16D TIẾN, xe đứng yên trước vạch 7,5 m), #22 `S12-F16D-CatCanVeBai` (cuối S05-F16D VỀ → đầu S04-F16D), #23 `S11-F4D-KhoiDongTaiBai` (cuối S01-F4D → đầu S03-F4D, xe đứng yên ở ô 3 GSE-A), #24 `S12-F4D-NoiDollyRaTapKet` (cuối S11-F4D → đầu S10-F4D ĐI, hai nhánh dolly rỗng / có ULD), #25 `S13-F4D-RoiXeNangVeDiemCho` (cuối S05-F4D → đầu S10-F4D VỀ, hai nhánh dolly rỗng / có ULD), #26 `S14-F4D-TraDollyVeBai` (cuối S10-F4D VỀ → đầu S04-F4D), #27 `S13-F16D-ThaoCanSauKeoTien` (cuối S08-F16D → đầu S05-F16D nhánh `Từ TW-01`, nhánh này về cổng bãi GSE-1 = đầu S12-F16D). Kịch bản nối thêm đủ bộ: `Sc(n, …)` + mục tiêu + bước (check_key = Id bước Unity) + `ScenarioRules` + state variants (xuất lại JSON từ Unity, `tools/scenario-states/gen.cjs`) + `ManualQuotes` + migration; LEARN tự tạo theo kịch bản; 10 bài PRACTICE EX01–EX05-F4D-…, EX01–EX05-F16D-… — Table 27 (mã đổi 09/11, bảng đối chiếu ở `docs/exercises/README.md`). `scenarios.fault_options` lưu `{ code, trigger: { type: TIME|STEP|ROUTE, value }, maxReactionSec }` (dạng Unity đọc), API đổi sang `{ faultCode, defaultTrigger }`; vùng tốc độ riêng của kịch bản lưu trong `completion_tolerances.speedZones` (ERD chỉ có `maps.speed_zones` = giới hạn hệ thống, BR-14). Đã seed (BE-02): 2 giáo trình, bản đồ TSN-APRON, 5 preset thời tiết, 18 score_rules, 19 kịch bản + mục tiêu + bước (migration, `ReferenceData.ScenarioSteps.cs`). **Bước kịch bản lấy từ code Unity (bản quyết định)**: `check_key` = mã bước của lớp bài học Unity; đổi bước ở Unity thì xuất lại (lệnh Editor dùng `LessonContentApplier.Export`) và sinh lại file, drawio chỉ để tham khảo. **Bộ phận xe (W-04) lấy từ danh mục "Tìm hiểu xe" của Unity** (`*ExploreCatalog.cs` trong `Scripts/Editor`): 35 bộ phận F16D + 35 F4D, và 3 thiết bị kéo đẩy là dòng `vehicles` riêng (BE-EQUIP: `TOWBAR_AERO`, `TOWBAR_HYDRO` loại `TOWBAR`, `DOLLY_5FT` loại `DOLLY`, mỗi cái 12 bộ phận, `highlight_key` = Id Unity) — thiết bị không có kịch bản / tốc độ, không tính MSG-27, vào `/client/content` ở danh sách riêng `equipment` (contract.31); thông số xe / thiết bị lấy từ bảng `Specs` mục tổng quan của danh mục Unity (`UnityVehicleSpecifications`, chỉ điền khi xe còn trống); file `ReferenceData.VehicleComponents.cs` sinh bằng `tools/vehicle-components` (không sửa tay), `VehicleComponentSeedService` chỉ thêm vào xe chưa có bộ phận nào (bộ phận Training Manager đã sửa không bị ghi đè). Portal không thêm / xoá bộ phận mà ngừng dùng (`vehicle_components.status`, lệch ERD có chủ ý). **Unity dùng chữ Portal sửa (Duy 28/11, contract.31)**: gói `/client/content` có mọi bộ phận kèm `status`, Unity phủ tên / vị trí / chức năng / cách dùng / kiểm tra / lưu ý an toàn lên danh mục có sẵn khớp theo `highlight_key` = Id Unity, ẩn bộ phận RETIRED, thông số xe vào mục Tổng quan. Vì vậy sửa bộ phận chỉ đổi phần chữ — `code`, `zone`, `highlight_key`, `display_order` giữ nguyên (`CatalogService.ApplyText`). 29 bài LEARN / PRACTICE định sẵn do `ContentSeedService` tạo lúc khởi tạo CSDL (qua `IExerciseService`, chủ bài là Training Manager `AGVS.CT-Duy` khi có — Duy 28/11 —, không có thì `agvs-system` Inactive), bỏ qua bài đã có theo mã.
- **Đẩy đổi nội dung cho Unity (Duy 09/12, contract.46)**: service sửa dữ liệu nằm trong `/client/content` gọi `IContentChangeNotifier.Publish(scope)` sau `SaveChanges` thành công (`CatalogService` → `catalog`, `SettingsService` → `settings`); `GET /client/events` (SSE) chuyển cho mọi Unity đang mở. Bộ nhớ trong một tiến trình API — chạy nhiều bản API thì phải đổi sang Postgres LISTEN/NOTIFY. Service mới sửa dữ liệu của gói cũng phải gọi Publish. `vehicles.overview` (jsonb, lệch ERD có chủ ý) = chữ bảng Tổng quan Unity hiện ở Tìm hiểu xe.
- **Giáo trình của xe (Duy 20/12, contract.67)**: bảng `vehicle_syllabi` (xe × bản giáo trình, lệch ERD có chủ ý) — chọn khi nạp PDF (bắt buộc ít nhất một xe), sửa bằng `PUT /syllabi/{id}/vehicles`; `syllabusCode` của xe đọc từ đây, xe chưa gán thì suy từ kịch bản.
- **Bản giáo trình (Duy 27/11, contract.27)**: mỗi dòng `syllabi` là một bản (mã + lần ban hành + sửa đổi + ngày, duy nhất theo `code, issue, revision`); kịch bản gắn với bản nó được dựng theo (`scenarios.syllabus_id`). Có giáo trình mới thì Training Manager nạp PDF (trang Giáo trình: `POST /manuals/preview` → `/confirm`, cùng bản thì thay file, khác thì thêm dòng mới) và đội phát triển phát hành bộ kịch bản mới theo bản đó; bộ cũ ngừng dùng nhưng giữ để truy vết. Một bài không trộn kịch bản của hai bản giáo trình (400 `stages`); `ExerciseSummary.outdatedSyllabus` khi kịch bản của bài theo bản không còn mới nhất. Câu trích tô nền ở `Modules/Manuals/ManualQuotes.cs` (chép từ gói ảnh cũ), máy chủ tìm khung khi nạp PDF.
- **Tham chiếu giáo trình (BE-REF, contract.22)**: `Modules/Manuals`. Tham chiếu của bài **suy từ kịch bản các giai đoạn** (mục của kịch bản, bước bắt buộc, quy tắc); `reference_procedure` của bài không bắt buộc và không còn tính vào tham chiếu. Chuỗi tham chiếu vẫn là chữ tự do ở kịch bản (`manual_section`), bước (`manual_reference`), quy tắc (`source`), vùng tốc độ (`source`) — `ManualReferenceParser` tách lúc đọc ("M-096 §8.5.3 bước 13 – 17; §8.6", "2.5.2 – 2.5.4", "ch.10 tr.10-1", "Phụ lục 3 §3.5" → mã `PL3:3.5`), phần không phải giáo trình (SRS, Đề xuất…) là nguồn khác. Thêm dạng ghi mới thì thêm test ở `ManualReferenceParserTests`. 4 bảng kỹ thuật ngoài ERD: `manual_editions` (file PDF đã nạp của một bản, `pdf_path`), `manual_pages` (mọi trang: số in, cỡ trang theo điểm PDF), `manual_sections` (mục lục cả cuốn, khung tiêu đề), `manual_quotes` (câu trích theo kịch bản); khung là jsonb tỉ lệ 0 – 1. Mục không có trong mục lục thì dùng mục cha (`exact = false`). Mã giáo trình ghi trong chuỗi ("M-096 §8.5") ứng với bản giáo trình của kịch bản trong bài, không lấy bản mới nhất.
- Đổi schema → **luôn qua migration**, không sửa tay CSDL. Đặt tên migration rõ nghĩa (`AddExerciseMode`…).

## 9. Git

Nhánh (`main` / `develop` / `feature`), commit, push, PR, phát hành: xem
**[`02_GIT_WORKFLOW.md`](./02_GIT_WORKFLOW.md)** — bắt buộc đọc.

## 10. Checklist trước khi báo xong

- [ ] Đang ở nhánh `feature/`/`fix/` tách từ `develop`; PR nhắm vào `develop` (không phải `main`)
- [ ] `dotnet build` 0 warning · `dotnet test` qua · `dotnet format AGVS.slnx --verify-no-changes` sạch (đúng lệnh CI chạy) · CI trên PR xanh
- [ ] Chạy với Postgres thật, gọi thử endpoint mới (thành công + ít nhất 1 lỗi)
- [ ] Endpoint mới có `.Produces`/`.WithSummary`, xuất hiện đúng trong `/openapi/v1.json`
- [ ] Có migration nếu đổi schema; không có bí mật thật trong commit
- [ ] Đã cập nhật `03_PROGRESS.md` (và `Agent-Rules/` nếu đổi quy ước)
