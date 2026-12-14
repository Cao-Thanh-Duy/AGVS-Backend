# Hợp đồng REST API AGVS (task 0.3)

`openapi.yaml` (OpenAPI 3.0.3) là **nguồn chuẩn** của API cho Web, Launcher, Unity — viết tay theo baseline v7.0
(phiếu đăng ký, SRS, SDD, Use case 49 UC, ERD — bản sao ở `docs/reports/`, `docs/diagrams/`). Backend cài đặt cho khớp; `/openapi/v1.json` sinh từ code phải trùng đường dẫn, field, mã lỗi.

## Dùng

```bash
# Mock server (trong AGVS_Web, đã có sẵn Prism)
npx prism mock ../AGVS-Backend/docs/api/openapi.yaml --port 4010 --dynamic=false
# Sinh type TypeScript
npx openapi-typescript ../AGVS-Backend/docs/api/openapi.yaml -o src/api/schema.d.ts
```

## Quy ước

- Base `/api/v1`, JSON camelCase, enum `UPPER_SNAKE` (riêng `client` của login giữ `launcher|portal`), thời gian ISO 8601 UTC, khoá UUID v7.
- Lỗi `{ code, message, details[{field,message}] }`; lỗi nghiệp vụ là HTTP 422 với `BusinessErrorCode`.
- Phân trang `?page&pageSize&sort&q` → `{ items, total, page, pageSize }`.
- Sửa đồng thời: gửi `rowVersion`, lệch → 409 `CONCURRENT_EDIT`.
- `x-permission` = quyền ở Table 7 SRS mà Backend kiểm tra.
- DTO Unity (`ClientContent`, `Sessions`) không dùng map/object tuỳ ý (JsonUtility).

## Thay đổi so với code / mock hiện tại

| Thay đổi | Ai phải sửa |
| --- | --- |
| `UserRole` → `ADMIN, TRAINING_MANAGER, INSTRUCTOR, TRAINEE` | Backend, Web, Launcher, Unity |
| Launcher cho phép TRAINEE, INSTRUCTOR, TRAINING_MANAGER (CLIENT_ACCESS) | Backend, Launcher |
| `UserProfile` thêm `email`, `mustChangePassword`; `classCode/className` deprecated | Backend, Web, Launcher |
| Launcher → Unity bằng vé `/auth/launch-ticket` + `/auth/exchange-ticket` (SRS v6.4 3.8.2, BR-42: Launcher luôn mở + hiển thị trạng thái) | Backend, Launcher, Unity |
| `GET /releases/latest` → `GET /client/version` | Backend, Launcher |
| "attempt" → **session**: `/sessions/start`, `/sessions/{id}/heartbeat`, `/sessions/{id}/telemetry`, `POST /sessions` | Backend, Unity |
| `TelemetryBatch.attemptId` → `sessionId` | Unity |
| Access 15' + refresh, phiên tối đa 8h (BR-02) | Backend |
| Portal: refresh token trong cookie `agvs_rt` (HttpOnly, SameSite=Strict), Web + API cùng tên miền (API dưới `/api`, dev dùng Vite proxy); body không còn `refreshToken` | Backend, Web |
| Một phiên Launcher / tài khoản (BR-43): đăng nhập máy khác → phiên cũ nhận 401 `AUTH_SESSION_REPLACED` (MSG-80) | Backend, Launcher, Unity |
| `LoginRequest.rememberMe` (ô Ghi nhớ L-01, BR-44); Launcher chỉ lưu refresh token khi chọn | Launcher |
| `PUT /me/password` trả 200 + `TokenResponse` (phiên hiện tại giữ đăng nhập, mọi phiên khác bị thu hồi) — contract.3 | Web, Launcher |
| contract.4 (SRS v6.5, giữ Conceptual ERD v2): `ExerciseVersionInput` bỏ `vehicleId` (xe = xe của kịch bản các stage, BR-37) và `weatherPresetId` (mỗi stage bắt buộc `startWeatherPresetId`); lượt học đi qua bài học (purpose LEARN, enrollment LEARN): `/sessions/start` + `POST /sessions` bỏ `scenarioId`, luôn gửi `exerciseVersionId`; `/client/exercises` thêm `learn`; `ExerciseSummary.purpose` | Backend, Web, Unity |
| contract.5 (SRS v6.6, BR-45): Launcher tự cập nhật qua `GET /launcher/update` (công khai, 204 khi chưa có bản ký); `POST /client-releases` thêm `app`, `signature`; `GET /client-releases` lọc `app`; `POST /sessions` không ghi telemetry trong transaction, lô telemetry lưu riêng | Backend, Web, Launcher |
| contract.6 (baseline v7.0, UC-49): `ExerciseVersionStatus` APPROVED → **READY** + **PUBLISHED**; thêm `POST /exercise-versions/{id}/publish` (READY → PUBLISHED) và `/withdraw` (PUBLISHED → READY), quyền `EXERCISE_REVIEW`; `/client/exercises.predefined` của học viên gồm cả bài PUBLISHED (thư viện luyện tập, không cần vào lớp); mã lỗi `EXERCISE_NOT_APPROVED` → `EXERCISE_NOT_READY`; audit `EXERCISE_PUBLISHED`, `EXERCISE_WITHDRAWN` | Backend, Web, Unity |
| contract.7 (07/11, góp ý review): thực thể tham gia (tàu bay, xe khác, nhân viên) do đội phát triển đặt sẵn trong kịch bản — bỏ `PUT /scenarios/{id}/apron-traffic` và audit `TRAFFIC_SAVED`; `Scenario.apronTraffic` chỉ đọc; tham chiếu SRS theo bản 51 chức năng (bỏ 3.5.3 Configure Apron Traffic; 3.12.5–3.12.9 thành 3.12.7–3.12.11) | Backend, Web |
| contract.8 (09/11, BE-05): `FaultCode` theo danh mục SRS Table 26/27 (`OBSTACLE`, `GROUND_CONTROL_STOP`, `TOWBAR_DISCONNECTED`, `HEADSET_LOST` thay `OBSTACLE_ON_ROUTE`, `PERSON_ON_ROUTE`, `TOWBAR_DISCONNECTION`); `ScenarioFaultOption.maxReactionSec`; `ApronMap.speedZones` thêm `vehicleCode`, `source`; `Scenario.apronTraffic` có thể null khi kịch bản chưa đặt thực thể | Backend, Web, Unity |
| contract.9 (09/11, BE-06): `MistakeType` = 15 `rule_key` của `score_rules` (`COLLISION_CRITICAL`, `COLLISION`, `OVERSPEED`, `OFF_ROUTE`, `STEP_MISSING`, `STEP_ORDER`, `STOP_POSITION`, `LIGHTS`, `PARKING_BRAKE`, `CHAIN_UNSTABLE`, `TOW_ANGLE`, `SIGNAL_IGNORED`, `DEFECT_NOT_REPORTED`, `EMERGENCY_TIMEOUT`, `TIME_LIMIT`) thay bộ tên cũ (`ROUTE_DEVIATION`, `STEP_SKIPPED`…) | Backend, Web, Unity |
| contract.10 (09/11, G-02/BE-08): `EvaluationRule.kind` = `MISTAKE` hoặc `REACTION` (khớp `evaluation_rules.kind`; điều kiện hoàn thành ở `completionConditions`); mã bài tự tạo `EX-0001`… | Backend, Web, Unity |
| contract.11 (10/11, BE-04): `GET /audit-logs/export` thêm `targetType`, 400 và 422 `EXPORT_TOO_LARGE`; nhật ký ghi thêm `LOGIN`, `LOGOUT`, `PASSWORD_CHANGED` | Backend, Web |
| contract.12 (10/11, G-03): `AssignmentStatus` thêm `CLOSED` (đóng tự động khi retire phiên bản bài); mã lớp 6 ký tự không gồm 0, O, 1, I; `POST /me/classes/join` mã sai dạng cũng trả `CLASS_CODE_INVALID` | Backend, Web, Launcher |
| contract.13 (10/11, BE-09): `EnrollmentStatus` thêm `COMPLETED` (enrollment LEARN sau lượt học hoàn thành); `/client/content` chỉ có xe ACTIVE và kịch bản ACTIVE của xe ACTIVE, `contentVersion` là hash nội dung (`c-` + 16 ký tự hex), `ETag` là `"<contentVersion>"`, `If-None-Match` nhận mã trần, có ngoặc kép, `W/"…"` hoặc danh sách; `/client/exercises` ẩn bài dùng kịch bản của xe ngừng dùng | Backend, Unity |
| contract.14 (10/11, BE-10): `SessionDetail.stages[]` thêm `scenarioCode` và `violations[]` dạng `SessionViolation` (= `ViolationRecord` + `penalty` do Backend tính, `feedbackMessage` của quy tắc); `/results/summary` thêm `traineeId`, `outcome`; `/results/export` thêm `outcome`; mô tả `sort` của `/results`. Chỉ thêm field, không đổi field cũ | Web (W-02, W-12, W-13), Launcher, Unity (S-06, S-07) |
| contract.15 (16/11, BE-07): `ClientRelease` thêm `app`, `fileName`, `signed`; trạng thái `SUPERSEDED`; `GET /downloads/{app}/{version}/{fileName}` công khai, có Range | Web (W-15), Launcher |
| contract.16 (19/11, BE-11): mã lỗi 403 `PASSWORD_CHANGE_REQUIRED` — tài khoản `mustChangePassword` chỉ gọi được `GET /me`, `PUT /me/password`, `/auth/refresh`, `/auth/logout` (BR-05); mật khẩu tạm quá 72 giờ → 401 `AUTH_INVALID` khi đăng nhập. Không đổi field | Web, Launcher (mở form đổi mật khẩu khi gặp mã này) |
| contract.20 (24/11, BE-PENALTY): `ScenarioRuleOption.penalty` (điểm trừ riêng của kịch bản, null = mặc định score_rules); `PUT /scenarios/{scenarioId}/rule-penalties` (danh sách đầy đủ, trong khoảng score_rules, bài định sẵn lên phiên bản mới). | Web (W-06 tab Điểm trừ theo kịch bản, W-08 điểm trừ mặc định) |
| contract.21 (25/11, BE-SEVERITY): `Severity` thêm `SEVERE` (Rất nặng 11–30), `SERIOUS` (Nghiêm trọng ≥ 31, không đánh rớt); mức độ của quy tắc do máy chủ suy từ điểm trừ khi lưu bài (bỏ lỗi `stages[i].rules[j].severity`), `CRITICAL` = Nguy hiểm (đánh rớt) chỉ cho loại lỗi critical của score_rules | Web (W-06, W-08, W-13 nhãn 5 mức), Unity (hiển thị: giá trị lạ hiện đang coi là Nhẹ) |
| contract.36 (28/11, GĐ4): `SessionStageRecord.entry` (CONTINUED / AUTO_TRANSITION) — Unity gửi khi nộp phiên, `SessionDetail.stages[].entry` trả lại cho W-13. Bài luyện tập định sẵn ghi rõ `branch` cho kịch bản nhiều cách làm (lên phiên bản mới lúc khởi động). Chỉ thêm field | Unity (gửi `entry`), Web (W-13 nhãn chuyển cảnh) |
| contract.35 (28/11, GĐ2 bài tập liền mạch): `Scenario.stateVariants` (schema `ScenarioStateVariant`, `ScenarioState` — trạng thái đầu / cuối theo nhánh, sinh từ Unity); `ExerciseStageInput.branch` (nhánh của kịch bản, null = Unity chọn; sai → 400 `stages[i].branch`); `ExerciseVersion.continuity`, `ExerciseValidationResult.continuity` (schema `StageContinuity`, chỉ cảnh báo, không chặn lưu / nộp). Chỉ thêm field | Web (W-08 cảnh báo, chọn nhánh), Unity (đọc `branch` của stage) |
| contract.27 (27/11, BE-MANUAL): mỗi `Syllabus` là một bản giáo trình (cùng mã, khác lần ban hành). Bỏ `POST /syllabi/{id}/manual` (gói zip), `GET /syllabi/{id}/manual/pages/{n}` (ảnh), `GET /manuals/usage`; thêm `GET /manuals`, `POST /manuals/preview` (PDF), `POST /manuals/preview/{uploadId}/confirm`, `GET /syllabi/{id}/manual/file` (PDF). `ManualPage.width/height` là cỡ trang (điểm PDF). `ExerciseVersionInput.referenceProcedure` không bắt buộc; `ExerciseSummary.outdatedSyllabus`; `ScenarioSummary.syllabusEdition` | Web (trang Giáo trình, pdf.js) |
| contract.22 (25/11, BE-REF): tag `Manuals` — `GET/POST /syllabi/{syllabusId}/manual` (mục lục + trang có ảnh; nạp gói zip từ `tools/manuals`), `GET /syllabi/{syllabusId}/manual/pages/{pageIndex}` (ảnh WebP, cần đăng nhập), `GET /manuals/usage`, `GET /exercise-versions/{versionId}/references`. Không đổi field cũ | Web (tab Tham chiếu giáo trình) |
| contract.54 (14/12, BE-VEHICLE-CRUD, hội đồng 12/12): thêm phương tiện mới bằng dữ liệu — `/vehicle-types`, `/action-types`, `POST/DELETE /vehicles`, `/vehicles/{id}/readiness`, `/publish`, `/models` (GLB, `/activate`, `/file`, `/thumbnail`), `/components/tree`, `/actions`; `Vehicle.status` thêm `DRAFT`, thêm `type`, `modelSource`, `drivable`, `thumbnailPath`; `VehicleCategory` thêm `CUSTOM`; `VehicleComponent.parentId`, `nodes`; mã lỗi `VEHICLE_INCOMPLETE`; `/client/content.customVehicles` (danh sách riêng). Trục, tâm, góc nhìn theo hệ toạ độ của GLB | Web (W-04; ô chọn xe lọc `drivable`), Unity (S-02, Tìm hiểu xe) |
| Mã lỗi mới: `AUTH_ACCOUNT_LOCKED`, `AUTH_TICKET_INVALID`, `DUPLICATE`, `CONCURRENT_EDIT`, `AUTH_SESSION_REPLACED` + `BusinessErrorCode` | Backend, mọi client |

Đổi hợp đồng: sửa file này trước, tăng `info.version`, ghi `Agent-Rules/03_PROGRESS.md` mục "Thay đổi hợp đồng API".
