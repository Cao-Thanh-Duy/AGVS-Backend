# 03_PROGRESS.md — Tiến độ AGVS-Backend

> Agent/thành viên: đọc mục **Đang mở** + 3 mục nhật ký mới nhất trước khi code. Xong việc thì thêm mục nhật ký
> MỚI LÊN ĐẦU (dùng mẫu cuối file) và cập nhật bảng trạng thái. Đổi quy ước → sửa file tương ứng trong `Agent-Rules/`.

## Trạng thái task Backend

| Task   | Nội dung                                                  | Trạng thái | Ghi chú                          |
| ------ | --------------------------------------------------------- | ---------- | -------------------------------- |
| CB-1.1 | Code base 3 lớp, CSDL, xác thực JWT, health, bản phát hành | ✅ Xong    | 15/10 · khớp 0.3 + bỏ Mongo 25/10 |
| 1.1    | API xác thực: đăng nhập, JWT, refresh, khoá tài khoản      | ✅ Xong    | gộp CB-1.1 + 1.21                |
| 0.3    | Chốt hợp đồng API (openapi chính thức) cho Web/Launcher    | ✅ Xong    | `docs/api/openapi.yaml` · 25/10  |
| 1.21   | Vé mở Unity, khoá TK, phiên 8h, 1 phiên Launcher, đổi MK   | ✅ Xong    | 25/10                            |
| 1.6    | Đăng nhập + phân quyền theo vai trò (Portal)              | 🔄 Một phần | login/refresh/logout/me đã có    |
| 1.7    | Quản lý người dùng + import Excel                         | ✅ Xong    | 09/11 · BE-03, API /users        |
| 1.8    | Phương tiện, kịch bản, tham số chấm điểm                  | 🔄 Một phần | xe, bộ phận, kịch bản xong (BE-05) |
| BE-05  | API danh mục: xe, bộ phận, kịch bản (SRS 3.4.1 – 3.4.3)   | ✅ Xong    | 09/11 · `/vehicles`, `/scenarios` |
| G-02   | Vòng đời Exercise Version WF-01 (#39, test trước #80)     | ✅ Xong    | 09/11 · `/exercise-versions/*`   |
| BE-08  | Soạn bài nhiều stage, quy tắc chấm (3.6.1, 3.6.2)         | 🔄 Gần xong | 09/11 · còn snapshot kịch bản (BR-20) |
| BE-09  | API nội dung cho Unity: /client/content, /client/exercises (2.19) | ✅ Xong | 10/11 · ETag theo hash nội dung |
| BE-10  | Kết quả W-12, chi tiết phiên W-13, lịch sử S-07, đang tập, dashboard W-02 (3.13) | ✅ Xong | 10/11 · `/results`, `/sessions/{id}`, `/dashboard` |
| G-04   | WF-03/WF-04: phiên tập, chấm điểm, enrollment (#41, test trước #82) | ✅ Xong | 10/11 · `/sessions/*` |
| G-03   | WF-02: lớp, vào lớp bằng mã, giao bài (#40, test trước #81) | ✅ Xong  | 10/11 · `/classes`, `/me/classes`, `/assignments` |
| BE-04  | Audit log: ghi mọi hành động, API xem và xuất CSV (3.5.5) | ✅ Xong    | 10/11 · `/audit-logs`            |
| BE-06  | API cấu hình mô phỏng: thời tiết, chấm điểm, tốc độ (3.5.2 – 3.5.4) | ✅ Xong | 09/11 · `/weather-presets`, `/score-rules`, `/speed-limits`, `/faults` |
| BE-01  | CSDL đủ 28 bảng theo Physical ERD v7.0 (G-01)             | ✅ Xong    | 09/11 · `AlignPhysicalErdV7`     |
| BE-11  | Triển khai VPS (Docker, nginx, sao lưu), log đúng mã lỗi, IP thật sau proxy, BR-05 chặn ở server, Administrator đầu tiên | ✅ Merge | 19/11 · `deploy/`; 20/11 nginx 4 tên miền Hisoft (PR fix/BE-11-nginx-4-ten-mien) |
| BE-REF | Tham chiếu giáo trình: sửa theo PDF, ảnh trang + mục lục, API tham chiếu của bài | 🔄 PR #149 | 24/11 · `FixManualReferencesFromPdf`, `AddManualPages`, `tools/manuals` |
| BE-02  | Seed tham chiếu: danh mục, 19 kịch bản, mục tiêu + bước (theo Unity), 19 bài LEARN + 10 bài PRACTICE | ✅ Xong | 09/11 `SeedReferenceCatalog`; 16/11 `SeedScenarioSteps`, `SyncScenarioStepsFromUnity`, `ContentSeedService` |

## Đang mở

### 2026-11-28 · GĐ5 · G-06 LÙI ở stand 30, nối liền G-08

**Đã làm** (nhánh `feat/gd5-g06-lui-stand30` tách từ `feat/gd5-5c-bom-vong-moc` — merge sau #186; Unity nhánh `/main/develop/GD5-G06-lui-stand30` cs:563; Duy 28/11: stand 20 mũi quay vào nhà ga nên không kéo tiến được — giữ G-08 ở stand 30, dời G-06 LÙI ra stand 30): `scenario_states.json` xuất lại, state variants S06-F16D nhánh LÙI: đầu `F16D_STAND30_WAIT22`, cuối `F16D_STAND30_NOSE` (= đầu S08-F16D). Migration `ScenarioS06F16DLuiStand30` (UpdateData `state_variants`). `StageContinuityTests`: S06 (trống nhánh) → S08 nay khớp hẳn.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372.
**Còn lại**: mục tiêu S06 vẫn ghi `targetCode` STAND-20-NOSE (một mục tiêu chung hai nhánh) — chưa tách theo nhánh.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-28 · GĐ5 5c · S06-F16D thêm bước bơm nâng vòng móc (pump-eye)

**Đã làm** (nhánh `feat/gd5-5c-bom-vong-moc` từ develop, độc lập với #183 – #185; Unity nhánh `/main/develop/GD5-5c-bom-vong-moc-banh-can` cs:562): S06-F16D nhánh TIẾN có thêm bước `pump-eye` "Chờ người hỗ trợ bơm nâng vòng móc ngang chốt móc trước" (M-096 §8.3.2 a – b). Thêm ở thứ tự 8 (cuối) để giữ `RequiredStepOrders` của bài đã soạn; Unity chạy bước theo checkKey của lớp bài học. `scenario_states.json` xuất lại (chỉ đổi số bước nhánh TIẾN 7 → 8). Migration `ScenarioS06F16DBomVongMoc` (một InsertData).
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### Thay đổi hợp đồng API (báo nhóm Web / Launcher / Unity)

- [ ] **contract.70 — lịch sử ghi lớp, khoá (Duy 22/12):** `SessionSummary` thêm `className`, `courseName` (null khi không phải bài giao); `SessionDetail` thêm `courseName`. Unity đã dùng; Web chưa hiện khoá ở chi tiết phiên.
- [ ] **contract.69 — tìm / lọc hàng chờ duyệt (Duy 21/12):** `GET /exercise-reviews?q=&vehicleId=` — `q` tìm tên, mã bài, người soạn; `vehicleId` chỉ bài dùng xe này. Web W-09 ô tìm + lọc xe, luôn gửi `sort=-submittedAt`. Unity không đổi.
- [ ] **contract.68 — thứ tự hàng chờ duyệt (Duy 21/12):** `GET /exercise-reviews?sort=-submittedAt` = bài mới nộp lên đầu; mặc định cũ nhất trước. Web W-09 nút Cũ nhất / Mới nhất trước. Unity không đổi.
- [ ] **contract.67 — gán giáo trình cho xe (Duy 20/12):** `ConfirmManualUploadRequest.vehicleIds` (bắt buộc, ít nhất một); `ManualSummary.vehicles` (`ManualVehicle`: id, code, name); `ManualUploadPreview.suggestedVehicleIds`; `PUT /syllabi/{syllabusId}/vehicles` `{ vehicleIds }` → `ManualSummary` (rỗng / xe lạ / trong thùng rác → 400 `vehicleIds`); `AuditAction` thêm `MANUAL_UPLOADED`, `MANUAL_VEHICLES_SAVED`. `syllabusCode` của xe nay lấy từ giáo trình đã gán (nhiều thì nối ", "), chưa gán thì suy từ kịch bản như cũ. Web: chọn xe khi tải giáo trình, sửa ở trang Giáo trình. Unity không đổi.
- [ ] **contract.66 — xếp loại tách thời gian (Hoàng 19/12):** `LevelSettings` đổi field: `excellentScore`, `goodScore` (từng bài), `summaryExcellentScore`, `summaryGoodScore`, `summaryAverageScore` (tổng kết học viên theo điểm TB), `fastTimePct`, `onTimePct` (bỏ `excellentTimePct`, `goodTimePct`, `averageTimePct`); enum `TimeRating` (FAST / ON_TIME / SLOW) + `timeRating` ở `SessionDetail`, `TraineeResult`, `ProgressTrainee`, `ProgressCell`. `ProgressTrainee.level` = mốc tổng kết của `averageScore` (bài quá hạn chưa làm tính 0). Web: W-06 nhóm Xếp loại, cột thời gian ghi mức.
- [ ] **contract.65 — xuất báo cáo khoá (Hoàng 19/12):** `GET /courses/{id}/report/file?format=PDF|CSV` (chỉ thêm endpoint; cùng phạm vi với `/courses/{id}/report`, giảng viên chỉ lớp của mình). PDF: ô tổng cả khoá, bảng từng lớp, xếp loại theo lớp, học viên từng lớp; CSV: mỗi dòng một học viên × một lớp. Web: nút Xuất PDF / CSV ở trang khoá học.
- [ ] **contract.64 — chấm của xe / thiết bị có sẵn (Duy 18/12):** không thêm field. `PUT /vehicles/{id}/components/{componentId}/anchor` nhận cả 5 xe / thiết bị có sẵn (trước 422), kiểm theo hộp bao model Unity xuất (`BuiltInModels`); `anchor` của bộ phận trong `/client/content.vehicles[]` / `equipment[]` có giá trị. Web: model 5 xe ở `/media/models/explore` để kéo chấm. Unity: bộ phận có `anchor` thì một chấm ở đó thay điểm neo danh mục.
- [ ] **contract.63 — chấm của bộ phận (Duy 18/12):** `VehicleComponent.anchor` ([x, y, z] hệ GLB hoặc null); `PUT /vehicles/{id}/components/{componentId}/anchor` `{ anchor }` (204; ngoài hộp bao model / thiếu toạ độ → 400 `anchor`; null = tự tính); `/client/content.customVehicles[].components[].hasAnchor`, `anchor`. Web: kéo chấm trên model. Unity: có chấm thì một chấm ở đó (bản cũ bỏ qua trường mới, vẫn tự tính).
- [ ] **contract.62 — đọc thử model (Duy 18/12):** `POST /vehicles/models/inspect` (multipart `file`, Training Manager) → `ModelInspection` (fileName, sizeBytes, triangleCount, meshCount, parts, clips, errors, warnings); không lưu gì; file hỏng / rỗng / quá cỡ → 200 kèm `errors`. Web: hộp Thêm xe / thiết bị hiện cấu trúc ngay khi chọn file. Unity không đổi.
- [ ] **contract.61 — bộ phận ẩn với học viên (Duy 18/12):** không đổi field. `POST /vehicles/{id}/structure/extract` tạo bộ phận mới ở trạng thái RETIRED (ẩn với học viên) và bộ phận có clip chỉ một hoạt động nháp hai bước; `PUT …/components/{componentId}/status` ACTIVE bật luôn các cấp cha đang ẩn; bộ phận đang ẩn của xe tự thêm lưu được vị trí / chức năng trống kể cả khi xe đang dùng. `readiness` báo "Chưa bật bộ phận nào cho học viên xem". Web: công tắc Hiện cho học viên. Unity không đổi (vốn ẩn bộ phận RETIRED).
- [ ] **contract.60 — xoá vĩnh viễn xe / thiết bị (Duy 17/12):** `DELETE /vehicles/{id}/purge` (chỉ phương tiện trong thùng rác; xoá hẳn model, bộ phận, hoạt động, file GLB; 204), chưa ở thùng rác → 422 `INVALID_STATE`; `AuditAction` thêm `VEHICLE_PURGED`. Web: nút Xoá vĩnh viễn trong thùng rác W-04.
- [ ] **contract.59 — thùng rác xe / thiết bị (Duy 17/12):** `POST /vehicles/{id}/trash` (chỉ phương tiện tự thêm đang RETIRED; có sẵn, đang dùng, bản nháp, đã ở thùng rác → 422 `INVALID_STATE`), `POST /vehicles/{id}/restore` (vẫn RETIRED); `GET /vehicles?trash=true` (Training Manager; vai trò khác nhận rỗng); `Vehicle.deletedAt`. `GET /vehicles` mặc định không gồm phương tiện trong thùng rác; vai trò khác Training Manager xem phương tiện trong thùng rác → 404. Dùng lại / đưa vào sử dụng khi còn trong thùng rác → 422. `AuditAction` thêm `VEHICLE_TRASHED`, `VEHICLE_RESTORED`. Web: W-04 nút Xoá ở phương tiện ngừng dùng, nút Thùng rác. Unity không đổi (phương tiện ngừng dùng vốn không vào gói).
- [ ] **contract.58 — clip trạng thái cho xe / thiết bị mới (Duy 16/12):** `POST /vehicles/{id}/structure/extract` → `ExtractStructureResult` (created, updated, actionsCreated, missingParts). `VehicleModel.parts` (`VehiclePart`: bộ phận đọc từ node `P_<mã>` + `extras.agvs`), `VehicleModel.missingParts`. `ActionType.selectable` (HIGHLIGHT, LABEL = false: không cho chọn, dữ liệu cũ vẫn đọc / phát); kiểu mới `STATE` (tham số `component` kiểu `COMPONENT` + `target` 0 – 100 %, máy chủ ghi kèm `params.clip`, `minClientVersion` 1.0.32). `/client/content.customVehicles[].components[].rig` (kind, clip, axis, color — chuỗi rỗng khi không có). File GLB có node P_ sai quy ước → 400 khi tải lên. Web (GĐ2): nút Lấy cấu trúc, bỏ Tô sáng / Nhãn chữ khỏi ô chọn, ô STATE. Unity (GĐ3): phát STATE.
- [ ] **contract.57 — thùng rác bản phát hành (Duy 16/12):** `DELETE /client-releases/{id}` (chuyển vào thùng rác, bản PUBLISHED → 422), `POST /client-releases/{id}/restore`, `DELETE /client-releases/{id}/purge` (chỉ bản trong thùng rác, xoá file trên máy chủ, 204); `GET /client-releases?trash=true`; `ClientRelease.deletedAt`; `AuditAction` thêm `RELEASE_TRASHED`, `RELEASE_RESTORED`, `RELEASE_PURGED`. Web: W-15 nút Xoá, xem Thùng rác.
- [ ] **contract.55 — soạn bộ phận nhanh (Duy 15/12):** `VehicleComponentInput.location`, `function` để chuỗi rỗng được khi xe / thiết bị tự thêm còn là bản nháp hoặc đang ngừng dùng; đang dùng hoặc có sẵn thì vẫn 400. `readiness` và `publish` báo bộ phận còn thiếu ("Cửa trượt trái: chưa có vị trí, chức năng").
- [ ] **contract.54 — thêm phương tiện mới (hội đồng 12/12):** `GET/POST /vehicle-types`, `GET /action-types`, `POST /vehicles`, `DELETE /vehicles/{id}` (chỉ nháp), `GET …/readiness`, `POST …/publish`, `GET/POST …/models`, `POST …/models/{modelId}/activate`, `DELETE …/models/{modelId}`, `GET …/models/{modelId}/file` (mọi người đăng nhập, Range, ETag), `GET/PUT …/thumbnail`, `PUT …/components/tree`, `GET …/actions`, `POST …/components/{componentId}/actions`, `PUT/DELETE …/actions/{actionId}`, `PUT …/actions/{actionId}/status`. `Vehicle` thêm `type`, `modelSource`, `drivable`, `thumbnailPath`, `status` thêm `DRAFT`; `VehicleCategory` thêm `CUSTOM`; `VehicleComponent` thêm `parentId`, `nodes`; `VehicleComponentInput.highlightKey` để trống được với phương tiện tải lên; `VehicleDetail.currentModelId`, `UpdateVehicleRequest.typeId`; mã lỗi `VEHICLE_INCOMPLETE`; `/client/content.customVehicles`. **Web phải lọc ô chọn xe theo `drivable`** (trước lọc theo category) trước khi có phương tiện mới trên máy chủ. Unity cũ không bị ảnh hưởng.
- [ ] **contract.53 — khoá học (hội đồng 12/12):** tag `Courses`: `GET/POST /courses`, `GET/PUT /courses/{id}`, `POST /courses/{id}/end`, `/reopen` (tạo / sửa / kết thúc / mở lại chỉ Training Manager), `GET /courses/{id}/report` (`CourseReport`). `ClassInput.courseId` (bắt buộc khi tạo), `TrainingClass.courseId / courseCode / courseName`, `GET /classes?courseId=`, `ClassInfo.courseId / courseName`, `ClientExercise.courseName` (bài giao). Web: trang Khoá học (TM), chọn khoá khi tạo lớp, báo cáo khoá. Unity: Bài được giao nhóm theo khoá → lớp.

- [ ] **contract.52 — trọng số chấm điểm (hội đồng 12/12):** `ScoringSettings.groups` (`MistakeGroupWeight`: hệ số nhóm SAFETY / PROCEDURE / DRIVING / TIME, 0,5 – 2, bước 0,1) + `stageWeight` (mặc định / khoảng trọng số giai đoạn) ở `GET/PUT /score-rules`; `ScoringSettings.rules[].group`; `ExerciseStageInput.weight` (ngoài khoảng → 422 `stages[i].weight`); `ExerciseVersion.groupWeights`; `EvaluationRule.group`, `weightedPenalty`; `SessionDetail.groupWeights`, `plannedStages[].weight`. Điểm trừ thật = điểm trừ × hệ số nhóm; điểm bài = trung bình có trọng số. Web: W-06, W-08, W-13. Unity: điểm tạm dùng `weightedPenalty` + trọng số giai đoạn.
- [ ] **contract.51 — tiến độ lớp:** `GET /classes/{classId}/progress` → `ClassProgress` (học viên × bài giao, mỗi học viên đã làm / đạt trên số bài giao, số bài tự học / tự luyện ngoài lớp, mỗi ô điểm theo cách lấy điểm của bài giao). Chỉ thêm endpoint. Web: trang Tiến độ lớp.
- [ ] **contract.50 — số phiên bản ở danh sách bài:** `ExerciseSummary.versionNumber` (số của phiên bản đang hiện ở dòng, cùng với `status`) và `currentApprovedVersionNumber` (bản READY / PUBLISHED hiện hành, null khi chưa có). Web W-07 ghi số phiên bản. Unity không đổi.
- [ ] **contract.49 — giao phiên bản cũ đã duyệt:** `AssignExerciseRequest.versionId` (tuỳ chọn) chọn một phiên bản READY / PUBLISHED của bài; bỏ trống = bản hiện hành như trước. Web W-11 thêm ô chọn phiên bản. Unity không đổi (bài giao vốn mang phiên bản cụ thể).

- [ ] **contract.47 — ngày của bài cho Unity:** `ClientExercise.createdAt`, `updatedAt`, `assignedAt` (chỉ thêm field). Unity sắp danh sách bài theo ngày.

- [ ] **contract.46 — đẩy đổi nội dung:** `VehicleDetail.overview` / `UpdateVehicleRequest.overview` (`VehicleOverview`: summary, location, usage, inspection, safetyNote); `GET /client/events` (SSE, `event: content-changed`, `data.scope` = catalog | settings). Web W-04: bỏ ô Hãng / Hướng dẫn, thêm 5 ô Tổng quan. Unity: nghe `/client/events`, có sự kiện thì tải lại `/client/content` và cập nhật màn đang mở.

- [ ] **contract.44 — giai đoạn dự kiến của phiên:** `SessionDetail.plannedStages[] { stageNumber, scenarioCode }` = mọi giai đoạn của phiên bản bài, kể cả giai đoạn học viên chưa làm. Web W-13 hiện dòng "Chưa làm · 0" và giải thích điểm bài (lỗi Nguy hiểm → 0; trung bình N giai đoạn, chưa làm tính 0 — contract.43). Thêm field, không đổi field cũ.

- [ ] **contract.43 — điểm bài có lỗi Nguy hiểm:** không đổi field, đổi ý nghĩa `SessionResult.score` / `training_sessions.score` của phiên bài (không phải phiên học): có lỗi CRITICAL ở bất kỳ giai đoạn nào → 0 (trước: vẫn là trung bình, chỉ FAILED); giai đoạn chưa làm tính 0 vào trung bình (trước: chỉ trung bình giai đoạn đã nộp). Điểm từng giai đoạn không đổi. Unity (FIX-diem-bai-tap-loi-nguy-hiem cs:717) tính giống hệt nên S-06 không còn lệch điểm tạm / điểm máy chủ. Web không phải sửa.

- [ ] **contract.41 — thời gian phiên:** `SessionStageRecord.startedAtSec`, `durationSec` (Unity gửi, giây đồng hồ thật); `SessionDetail.timeLimitMin`, `stages[].estimatedMinutes`; `InProgressSession.elapsedSec` (từ heartbeat). Chỉ thêm field. Web W-13 hiện thời gian từng giai đoạn so với ước tính, W-12 đang tập hiện đã làm.

- [ ] **contract.40 — thời gian ước tính:** `ScenarioSummary.estimatedMinutes` / `Scenario.estimatedMinutes` (phút, gồm xử lý sự cố; = thời gian của giai đoạn); `MistakeType` thêm `STAGE_OVERTIME` (score_rules mặc định 10, khoảng 5 – 30, gắn được mọi giai đoạn như TIME_LIMIT); `timeLimitMin` < tổng `estimatedMinutes` các giai đoạn → 422 `OUT_OF_RANGE` field `timeLimitMin`. Web W-08: hiện thời gian từng giai đoạn + tổng, chặn tổng nhỏ hơn. Unity: đồng hồ đếm ngược giai đoạn / cả bài, quá giờ giai đoạn ghi STAGE_OVERTIME. **Phát hành Backend trước Unity** (máy chủ cũ từ chối loại lỗi lạ).

- [ ] **contract.36 — GĐ4:** `SessionStageRecord.entry` (CONTINUED / AUTO_TRANSITION), có cả trong `SessionDetail.stages[]`. Chỉ thêm field. Unity GĐ4 đã gửi; Web W-13 nhãn chuyển cảnh.

- [ ] **contract.35 — GĐ2 bài liền mạch:** `Scenario.stateVariants` (`ScenarioStateVariant`, `ScenarioState`), `ExerciseStageInput.branch` (sai → 400 `stages[i].branch`), `ExerciseVersion.continuity`, `ExerciseValidationResult.continuity` (`StageContinuity`, chỉ cảnh báo). Chỉ thêm field. Web (GĐ3): cảnh báo + chọn nhánh ở W-08; Unity (GĐ4): đọc `branch` của stage.

- [ ] **contract.31 — BE-CLIENT:** `ClientContentPackage.equipment` (thiết bị kéo đẩy, dạng VehicleDetail); `vehicles[].components` / `equipment[].components` có cả bộ phận RETIRED kèm `status` (trước: bỏ hẳn). `PUT /vehicles/{id}/components/{componentId}` chỉ đổi phần chữ, giữ `code`, `zone`, `highlightKey`, `displayOrder`. Unity phủ chữ bộ phận / thông số lên màn tìm hiểu; Web khoá 4 trường đó.

- [ ] **contract.30 — BE-EXERCISES:** `ExerciseSummary.ownerName` (họ tên người soạn). Giảng viên chỉ thấy bài của mình và bài người khác đã đăng (PUBLISHED); xem phiên bản chưa đăng của người khác → 403.

- [ ] **contract.29 — BE-CLASS:** `SessionDetail` thêm `className`, `assignedBy`, `commentedBy`, `commentedAt`; `TraineeResult` thêm `latestComment`, `commentedBy`, `commentedAt`, `commentedSessionId` (chỉ thêm field). Web W-11 tab Bài đã giao, W-13 hiện lớp.

- [ ] **contract.27 — BE-MANUAL:** giáo trình theo bản (mỗi `syllabi` một lần ban hành), nạp PDF thay gói zip: `GET /manuals`, `POST /manuals/preview`, `POST /manuals/preview/{uploadId}/confirm`, `GET /syllabi/{id}/manual/file`; bỏ endpoint ảnh trang và `/manuals/usage`. `referenceProcedure` không bắt buộc, tham chiếu của bài suy từ kịch bản; bài không trộn kịch bản hai bản giáo trình (400 `stages`); `ExerciseSummary.outdatedSyllabus`, `ScenarioSummary.syllabusEdition`. Web: trang Giáo trình, pdf.js thay ảnh.

- [ ] **contract.26 — BE-DEMO:** tên đăng nhập nhận dấu `-` và giữ chữ hoa (`AGVS.CT-Duy`), trùng / đăng nhập không phân biệt hoa thường. `GET /users/username-suggestion?fullName=` → `{ username }` (Admin). `UserImportPreview.rows[].usernameGenerated` (ô userName trống → hệ thống sinh). Web P-06 hiện tên tự tạo, P-07 đánh dấu "tự tạo"; Launcher / Unity không đổi (gửi tên như người dùng gõ). `PUT /sessions/{id}/comment` chỉ cho phiên ASSIGNED và chỉ người đã giao bài đó (Training Manager không còn nhận xét mọi phiên) → 403; `SessionDetail.canComment`. Web W-13 chỉ hiện ô nhận xét khi `canComment`.

- [ ] **contract.26 — BE-ADMIN:** `CreateUserRequest.role` / `AssignRoleRequest.role` không nhận ADMIN; thêm `ClientRelease.downloadCount`, `Dashboard.launcherDownloadCount` (Web: bỏ lựa chọn Quản trị viên, hiện lượt tải ở dashboard Admin).

- [ ] **contract.25 — BE-EQUIP:** `VehicleCategory` thêm `TOWBAR`, `DOLLY` (thiết bị kéo đẩy). `GET /vehicles` trả thêm 3 thiết bị `TOWBAR_AERO`, `TOWBAR_HYDRO`, `DOLLY_5FT` có bộ phận + thông số; F16D / F4D bỏ 12 bộ phận `EXTERNAL_EQUIPMENT` (chuyển sang thiết bị). Thiết bị không tính vào `LAST_ACTIVE_VEHICLE`, không nhận giới hạn tốc độ, **không** vào `/client/content` (Unity / Launcher không đổi). Web: tab "Thiết bị kéo đẩy" ở W-04, lọc thiết bị khỏi chỗ chọn xe.

- [ ] **contract.24 — BE-RESULTS:** `TraineeResult.className`, `assignmentId` thành nullable (null = tự luyện ngoài lớp); thêm `kind` (`EnrollmentType`: ASSIGNED | LEARN | PRACTICE) và `lastSessionId` (phiên gần nhất, mở W-13). `/results`, `/results/summary`, `/results/export` thêm query `source` = CLASS | SELF (bỏ trống = cả hai). Mặc định W-12 giờ có cả lượt tự luyện ngoài lớp. Web: ô Lớp thêm "Chỉ bài giao qua lớp" / "Tự luyện (ngoài lớp)", bấm dòng mở phiên.

- [ ] **contract.23 — QA-1126:** không đổi field. Hành vi mới: `POST /exercises` và nhân bản bài tạo đồng thời không còn 500; `POST /me/classes/join` đồng thời → 422 `ALREADY_MEMBER`; `POST /classes/{id}/assignments` đồng thời → 409 `DUPLICATE`; `speedLimitKmh` > mục tiêu kịch bản → 422 `OUT_OF_RANGE`; `stages[i].routeCode` / `startPointCode` lạ → 400; publish bản không phải hiện hành → 422 `INVALID_STATE`, publish bản mới rút bản PUBLISHED cũ về READY; `currentApprovedVersionId` có thể null khi bài còn bản READY cũ; `/client/exercises` `assigned` một dòng / phiên bản (`className` có thể là "Lớp A, Lớp B"); 429 theo IP: đăng nhập 60/phút, đổi vé 120/phút riêng. Web: giới hạn tốc độ ở trình soạn bài lấy mục tiêu kịch bản.

- [ ] **contract.22 — BE-REF:** tag `Manuals`: `GET /syllabi/{id}/manual` (mục lục + trang có ảnh), `POST /syllabi/{id}/manual` (nạp gói zip từ `tools/manuals`, Training Manager), `GET /syllabi/{id}/manual/pages/{pageIndex}` (ảnh WebP, cần đăng nhập Portal, ETag), `GET /manuals/usage`, `GET /exercise-versions/{id}/references` (mục, trang, khung tiêu đề, câu trích, chỗ dùng). Web: tab Tham chiếu giáo trình ở trang xem bài và P-10.

- [ ] **contract.21 — BE-SEVERITY:** `Severity` thêm `SEVERE` (Rất nặng 11–30) và `SERIOUS` (Nghiêm trọng ≥ 31, không đánh rớt); `CRITICAL` = Nguy hiểm (đánh rớt) chỉ cho loại lỗi critical của score_rules. Mức độ của quy tắc do máy chủ suy từ điểm trừ khi lưu bài (bỏ lỗi `stages[i].rules[j].severity`). Web hiện nhãn 5 mức; Unity đang coi giá trị lạ là Nhẹ (chỉ ảnh hưởng chữ hiển thị).

- [ ] **contract.20 — BE-PENALTY:** `Scenario.ruleOptions[].penalty` (điểm trừ riêng của kịch bản, null = mặc định score_rules); `PUT /scenarios/{id}/rule-penalties` `{ penalties: [{ ruleKey, penalty }], rowVersion }` (Training Manager; danh sách đầy đủ, loại lỗi ngoài kịch bản → 400 `penalties[i].ruleKey`, ngoài khoảng score_rules → 400 `penalties[i].penalty`, rowVersion cũ → 409). Web W-06 sửa được, W-08 lấy làm điểm trừ mặc định.

- [ ] **contract.19 — BE-RULES:** `Scenario.ruleOptions` (chỉ đọc): loại lỗi kịch bản cho phép kèm `requirement` (REQUIRED / OPTIONAL / CONDITIONAL), `condition` (NIGHT_OR_WEATHER / FAULT) và mẫu quy tắc (trigger, cách phát hiện, mức, lời nhắc). Lưu bài có quy tắc ngoài danh sách → 400; thiếu quy tắc bắt buộc → `EXERCISE_INCOMPLETE`. Web W-08 chỉ cho chọn loại lỗi trong danh sách.

- [ ] **contract.18 — BE-FIX:** `GET /exercises` thêm tham số `purpose` (LEARN / PRACTICE / CUSTOM). Web W-07 lọc theo loại bài.

- [ ] **contract.17 — BE-U16:** `VehicleComponent.status` (ACTIVE / RETIRED); `PUT /vehicles/{id}/components/{componentId}/status` ngừng dùng / dùng lại bộ phận; bộ phận RETIRED không có trong `/client/content`. Web W-04 bỏ nút thêm / xoá bộ phận, thay bằng Ngừng dùng / Dùng lại.

- [ ] **contract.16 — BE-11:** mã 403 `PASSWORD_CHANGE_REQUIRED`: tài khoản `mustChangePassword` chỉ gọi được `GET /me`, `PUT /me/password`, refresh, logout (kể cả xin vé mở Unity cũng bị chặn); mật khẩu tạm quá 72 giờ → 401 `AUTH_INVALID`. Web và Launcher vốn đã mở form đổi mật khẩu khi `mustChangePassword`; gặp mã này thì mở lại form.

- [ ] **contract.15 — BE-07:** `ClientRelease` thêm `app`, `fileName`, `signed`; trạng thái thêm `SUPERSEDED` (bản bị bản mới thay); `GET /downloads/{app}/{version}/{fileName}` công khai, có Range (Launcher tải tiếp). Web W-15 và Launcher LCH-02 dùng được.

- [ ] **contract.14 — BE-10:** vi phạm trong `SessionDetail` thêm `penalty` (Backend tính) và `feedbackMessage`; stage thêm `scenarioCode`;
  `/results/summary` thêm `traineeId`, `outcome`; `/results/export` thêm `outcome`. Web W-02, W-12, W-13 (WEB-10) và Unity S-06, S-07 dùng được.
- [ ] **contract.13 — BE-09:** `EnrollmentStatus` thêm `COMPLETED` (enrollment LEARN); `/client/content` chỉ có xe và kịch bản ACTIVE, `contentVersion` là hash nội dung
  (`c-` + 16 hex), `ETag` = `"<contentVersion>"`, `If-None-Match` nhận mã trần / có ngoặc kép / `W/"…"` / danh sách. Unity (U-01, U-10, U-11) dùng được.
- [ ] **contract.12 — G-03:** `AssignmentStatus` thêm `CLOSED` (đóng tự động khi retire phiên bản bài); mã lớp 6 ký tự không gồm 0, O, 1, I;
  vào lớp bằng mã sai dạng cũng trả `CLASS_CODE_INVALID`. Web W-10/W-11/P-11/P-12 (WEB-08) và Launcher P-15 dùng được API này.
- [ ] **contract.11 — BE-04:** `GET /audit-logs/export` thêm `targetType`, 400 và 422 `EXPORT_TOO_LARGE`; nhật ký ghi thêm LOGIN, LOGOUT,
  PASSWORD_CHANGED. Web W-14 (WEB-09) dùng được API này.
- [ ] **contract.10 — G-02/BE-08:** `EvaluationRule.kind` = `MISTAKE` hoặc `REACTION` (thay `COMPLETION`); mã bài tự tạo `EX-0001`…
  Web W-07/W-08/W-09/P-10 (WEB-06, WEB-07) dùng được API bài tập.
- [ ] **contract.9 — BE-06:** `MistakeType` = 15 `rule_key` của `score_rules` (`COLLISION_CRITICAL`, `OFF_ROUTE`, `STEP_MISSING`, `STEP_ORDER`,
  `STOP_POSITION`, `EMERGENCY_TIMEOUT`, `TIME_LIMIT`…) thay `ROUTE_DEVIATION`, `STEP_SKIPPED`… Web W-06/W-08 (WEB-05) và Unity (vi phạm) dùng mã mới.
- [ ] **contract.8 — BE-05:** `FaultCode` theo danh mục SRS (`OBSTACLE`, `GROUND_CONTROL_STOP`, `TOWBAR_DISCONNECTED`, `HEADSET_LOST`);
  `ScenarioFaultOption.maxReactionSec`; `ApronMap.speedZones` thêm `vehicleCode`, `source`; `Scenario.apronTraffic` nullable.
  Web W-04/W-05/P-08/P-09 (WEB-04) sinh lại type; Unity đọc mã sự cố mới.
- [ ] **contract.6 — baseline v7.0 (UC-49):** trạng thái READY/PUBLISHED thay APPROVED; `publish`/`withdraw`; `EXERCISE_NOT_READY`.
  Web W-07/W-08/W-09 thêm nút Publish/Withdraw và trạng thái Ready/Published; Unity đọc bài PUBLISHED trong `predefined`.
- [ ] **contract.5 — Launcher tự cập nhật (SRS v6.6, BR-45):** Launcher dùng `GET /launcher/update`; Web W-15 thêm `app`, `signature`.
- [ ] **0.3 — hợp đồng chính thức `docs/api/openapi.yaml`** (bảng đầy đủ ở `docs/api/README.md`):
  - Web: trỏ `mock` + `gen:api` sang `../AGVS-Backend/docs/api/openapi.yaml`, bỏ `mock/openapi.yaml` tạm.
  - Mọi client: vai trò `ADMIN|TRAINING_MANAGER|INSTRUCTOR|TRAINEE`; mã lỗi mới `AUTH_ACCOUNT_LOCKED`,
    `AUTH_TICKET_INVALID`, `DUPLICATE`, `CONCURRENT_EDIT`, 422 + `BusinessErrorCode`.
  - Launcher: cho phép Instructor/TrainingManager; `GET /client/version` thay `/releases/latest`; vé `launch-ticket`.
  - Unity: `TelemetryBatch.attemptId` → `sessionId`; dùng `/sessions/start|{id}/heartbeat|{id}/telemetry`, `POST /sessions`.
  - Backend: ✔ auth khớp contract.3 (PR #23, #30). contract.4 (bài tập, phiên tập) chưa có code — làm ở 1.3, 2.2–2.4.

- [ ] **Đã có code:** `/auth/login|refresh|logout|launch-ticket|exchange-ticket`, `/me`, `PUT /me/password`, `/health`,
      `/launcher/releases/latest` (công khai), `/client/version`. Web chạy Backend thật qua Vite proxy `/api`
      (cookie `agvs_rt` cần cùng tên miền); Launcher thay `loginMock` bằng `POST /auth/login` với `client: "launcher"`.

### Việc còn treo

- [x] `POST /client-releases` (app, signature), `GET /client-releases`, rollback, `GET /downloads/...` — BE-07 16/11 (lưu đĩa máy chủ; MinIO khi cần chỉ thay `IReleaseStorage`).
- [x] BE-02 phần 2a (16/11): mục tiêu (tuyến, điểm xuất phát) + 165 bước của 19 kịch bản — `SeedScenarioSteps`.
- [x] BE-02 phần 2b (16/11): 19 bài LEARN + 10 bài PRACTICE (`ContentSeedService`). Cũ: theo đặc tả
      `docs/exercises/AGVS_Scenarios_19.drawio`, `AGVS_Exercises_10.drawio` (nhóm soạn xong 12/11 – 15/11).
- [ ] ERD cần thêm cột `training_sessions.current_stage` (smallint, null) — đã có trong CSDL từ BE-10 (migration `AddSessionCurrentStage`), lệch ERD có chủ ý.
- [ ] (tuỳ chọn) Lưu gói lên MinIO thay đĩa máy chủ: cài `IReleaseStorage` mới; hiện `LocalReleaseStorage` (`Releases:Root`).
- [ ] Test tích hợp với Testcontainers (Postgres thật) cho endpoint.
- [ ] CI GitHub Actions: build + test + xuất `openapi.json`.
- [ ] Máy dev có Postgres khác chiếm 5432 → AGVS dùng **5433** (đã ghi trong docker-compose + appsettings).

## Nhật ký (mới nhất ở trên)

### 2026-12-22 · BE-LICH-SU-LOP-KHOA · Lịch sử ghi lớp, khoá; vào lại lớp thì bài giao tính từ đầu (contract.70)

**Đã làm** (nhánh `feature/BE-TEST-LICH-SU-ROI-LOP`; Duy 22/12): `SessionSummary` thêm `className`, `courseName`, chi tiết phiên thêm `courseName`; rời lớp vẫn còn. Bị xoá khỏi lớp rồi vào lại: kết quả, số lượt, lỗi, số người đạt của bài giao chỉ tính lượt kết thúc sau `class_members.joined_at` (`AttemptStats.For`, `CountPassedAsync`); lượt cũ vẫn ở lịch sử.
**Kiểm tra**: build 0 lỗi; test 526/526; truy vấn thật trên dữ liệu demo (594 lượt bài giao, không lượt nào trước ngày vào lớp).
**Thay đổi hợp đồng API**: contract.70 (chỉ thêm trường).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-21 · BE-DEMO-5-KHOA · Dữ liệu demo 5 khoá, 20 lớp, ~150 học viên

**Đã làm** (nhánh `feature/BE-DEMO-5-KHOA`; Duy 21/12: dữ liệu demo chuẩn chỉnh để sinh lại trên VPS — xoá CSDL rồi sinh lại, khoảng 150 học viên, 2 khoá xong · 2 đang học · 1 sắp mở): `DemoDataService` trải 84 ngày (12 tuần). Khoá K15 (F4D) và K16 (F16D) đã kết thúc — 8 lớp G01 – G08 đã lưu trữ, bài giao hết hạn trước ngày lưu trữ; K17 (5 lớp G09 – G13) và K18 (4 lớp G14 – G17) đang học, bài cuối còn hạn; K19 bắt đầu tuần sau — 3 lớp G18 – G20 PLANNED có học viên, chưa giao bài. 148 học viên + 2 tài khoản nhóm, nhập theo 3 đợt trước mỗi đợt khoá, xếp lớp theo thứ tự nhập (không vào lớp trước ngày có tài khoản), 4 người chưa vào lớp; thêm 2 giảng viên (`AGVS.NH-Long`, `AGVS.VT-Hanh`). Tự luyện ngoài lớp tính từ lớp đầu tiên của học viên; học viên chỉ ở lớp sắp mở chưa có lượt nào. Bài tự soạn dời vào 4 tuần gần đây, tên theo lớp mới (G09, G10, G14).
**Kiểm tra**: build Release 0 warning; test 522/522; CSDL trống riêng: seed 60 giây — 150 học viên, 20 lớp, 996 phiên; K15 / K16 ENDED, lớp Archived; K17 / K18 lớp Active 26 – 47 phiên mỗi lớp; K19 3 lớp Planned 0 bài; `/dashboard`, `/courses/{id}/report` (K15, K17, K19), `/exercise-reviews` 200.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §3, §8; 03.

### 2026-12-21 · BE-DUYET-TIM-LOC-XE · Hàng chờ duyệt tìm và lọc theo xe (contract.69), "thùng rác" thành "Lưu trữ"

**Đã làm** (nhánh `feature/BE-DUYET-TIM-LOC-XE`; Duy 21/12: W-09 bỏ nút cũ nhất / mới nhất, mặc định mới nhất, thêm tìm kiếm và lọc theo xe; đổi chữ thùng rác thành Lưu trữ): `GET /exercise-reviews` nhận `q` (tên, mã bài, tên đăng nhập / họ tên người soạn, ILIKE) và `vehicleId` (bài có giai đoạn dùng kịch bản của xe này). Câu báo lỗi INVALID_STATE của xe / thiết bị và bản phát hành nói "Lưu trữ" thay "thùng rác" (mã lỗi, endpoint giữ nguyên). Không đổi CSDL.
**Kiểm tra**: build Release 0 warning; test 523/523 (1 mới: tìm theo tên, lọc xe, kết hợp); format sạch. Postgres dev + Web: lọc F4D còn bài "Lùi dolly vào ô", tìm "dolly" cùng kết quả.
**Thay đổi hợp đồng API**: contract.69 (chỉ thêm tham số).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-21 · BE-DUYET-SAP-XEP · Hàng chờ duyệt xếp được mới nhất trước (contract.68)

**Đã làm** (nhánh `feature/BE-DUYET-SAP-XEP`; Duy 21/12: W-09 thêm bộ lọc mới nhất / cũ nhất để bài mới nộp lên đầu): `GET /exercise-reviews` nhận `sort=-submittedAt` (mới nhất trước); bỏ trống hoặc `submittedAt` giữ cũ nhất trước như cũ. Repository / service thêm cờ `newestFirst`. Không đổi CSDL.
**Kiểm tra**: build Release 0 warning; test 522/522 (1 mới: xếp mới nhất trước); format sạch. Postgres dev + Web: `AGVS.CT-Duy` W-09 mặc định bài 23/11 ở đầu, chọn Mới nhất trước gửi `sort=-submittedAt`, bài 03/12 lên đầu.
**Thay đổi hợp đồng API**: contract.68 (chỉ thêm tham số).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-20 · BE-UI-ISSUE-2012 · Lượt bị ngắt không xếp thời gian, tên lớp demo dạng "G… - …"

**Đã làm** (nhánh `fix/BE-UI-ISSUE-2012`; Duy 20/12: tài liệu UI issue #02 — lượt bị ngắt 0:17 vẫn ghi "Nhanh · 4%"; tên các lớp nên đồng nhất "G… - …"): `SessionAttempt.TimePct` trả null với lượt ABORTED, nên W-12 / W-13 / tiến độ lớp không còn xếp Nhanh / Chậm cho lượt không làm xong (trung bình % thời gian cũng bỏ lượt này). Dữ liệu demo: lớp đổi tên G10 – G14 ("G11 - Kéo đẩy tàu bay F16D", "G12 - Vận hành xe đầu kéo F4D", "G13 - Xe đầu kéo F4D cơ bản", "G14 - Đẩy lùi tàu bay F16D", "G10 - Lớp thử nghiệm (đã kết thúc)"); khoá học lấy từ trường riêng `ClassPlan.Course` thay vì cắt từ tên lớp; tên bài demo nhắc lớp đổi theo. Chỉ áp khi CSDL trống (seed demo) — lớp đã có trên VPS không đổi.
**Kiểm tra**: build Release 0 warning; test 521/521 (1 mới: lượt bị ngắt không có % thời gian, lượt xong vẫn có); format sạch.
**Thay đổi hợp đồng API**: không (`timePct` / `timeRating` null với lượt bị ngắt).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-20 · BE-BO-XEP-LOAI · Báo cáo tổng kết lớp / khoá bỏ xếp loại Giỏi / Khá / Trung bình

**Đã làm** (nhánh `feature/BE-BO-XEP-LOAI`; Duy 20/12: bỏ xếp loại Giỏi - Khá - Trung bình, xuất báo cáo cũng bỏ): PDF / CSV tổng kết lớp (`ClassReportWriter`) và khoá (`CourseReportWriter`) bỏ cột / dòng xếp loại, bảng "Xếp loại học viên theo lớp", dòng "Xếp loại cả khoá"; CSV bỏ cột `level`. Giữ % thời gian kèm Nhanh / Đúng giờ / Chậm. API vẫn trả `level` như cũ (không đổi hợp đồng), Web thôi hiện.
**Kiểm tra**: build Release 0 warning; test 520/520 (CSV tổng kết lớp không còn "Giỏi"); format sạch.
**Thay đổi hợp đồng API**: không (CSV báo cáo bớt cột `level`).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-20 · BE-GIAO-TRINH-GAN-XE · Gán bản giáo trình cho một hoặc nhiều xe / thiết bị (contract.67)

**Đã làm** (nhánh `feature/BE-GIAO-TRINH-GAN-XE`; Duy 20/12: tải giáo trình lên thì gán cho 1 hoặc nhiều loại xe): bảng `vehicle_syllabi` (xe × bản giáo trình, lệch ERD có chủ ý; migration `GiaoTrinhGanXe` gán sẵn: xe có kịch bản theo bản nào thì bản đó, cần kéo → M-096, dolly → M-095 bản mới nhất). `ConfirmAsync` bắt chọn ít nhất một xe (`vehicleIds`), lưu cùng giao dịch với PDF; `SetVehiclesAsync` + `PUT /syllabi/{id}/vehicles` sửa sau (audit `MANUAL_VEHICLES_SAVED`). Danh sách giáo trình có `vehicles`; xem trước PDF gợi ý xe (bản đã gán, bản mới thì theo bản mới nhất cùng mã). `VehicleSyllabusCodesAsync` lấy từ giáo trình đã gán, chưa gán thì suy từ kịch bản — xe tự thêm (F16E) nay hiện được giáo trình.
**Kiểm tra**: build Release 0 warning; test 520/520; format sạch. Postgres dev: migration chạy — M-095 → DOLLY_5FT, F4D; M-096 → F16D, TOWBAR_AERO, TOWBAR_HYDRO; PUT rỗng / xe lạ → 400 `vehicleIds`, giảng viên 403, không token 401; thêm F16E → 200, `GET /vehicles/{F16E}` có `syllabusCode` VJC-VJAA-M-096; đã trả lại như cũ; `/openapi/v1.json` có đường dẫn mới.
**Thay đổi hợp đồng API**: contract.67.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-19 · BE-XEP-LOAI-TACH-THOI-GIAN · Xếp loại theo điểm, thời gian xếp riêng (contract.66)

**Đã làm** (nhánh `feature/BE-XEP-LOAI-TACH-THOI-GIAN` tách từ #292 — merge sau #292; Hoàng 19/12: điểm TB ≥ 80 thì phải Giỏi, điều kiện thời gian là xếp khác, tổng kết thì xếp khác — chốt mốc 80 / 65 / 50 và Nhanh / Đúng giờ / Chậm):
- Từng bài / lượt: không đạt = Cần luyện thêm; đạt thì ≥ 90 Giỏi, ≥ 80 Khá, còn lại Trung bình — không còn xét thời gian.
- Tổng kết học viên (lớp, khoá): theo điểm TB theo trọng số bài giao, bài quá hạn không cho làm trễ / đã đóng mà chưa làm tính 0 (thay luật trung bình xếp loại từng bài của Duy 15/12): ≥ 80 Giỏi, ≥ 65 Khá, ≥ 50 Trung bình.
- Thời gian xếp riêng `TimeRating`: ≤ 80 % Nhanh, ≤ 100 % Đúng giờ, còn lại Chậm.
- Mốc chỉnh ở W-06 (`LevelSettings` 7 mốc). Migration `XepLoaiTachThoiGian`: đổi tên `LEVEL_EXCELLENT_TIME` → `LEVEL_FAST_TIME`, `LEVEL_GOOD_TIME` → `LEVEL_ON_TIME` (giữ giá trị đã chỉnh), thay `LEVEL_AVERAGE_TIME` bằng `LEVEL_SUMMARY_EXCELLENT`, thêm `LEVEL_SUMMARY_GOOD`, `LEVEL_SUMMARY_AVERAGE`.
- PDF / CSV tổng kết lớp, khoá: cột thời gian ghi "49,2% · Nhanh", CSV thêm `timeRating`.
**Kiểm tra**: build 0 warning; test 520/520 (mới: mốc từng bài, mốc tổng kết 80 / 65 / 50, mốc thời gian, bài quá hạn tính 0, lưu / từ chối mốc ở W-06); format sạch. Postgres dev: migration chạy; K19-A (ảnh Hoàng gửi) học viên TB 82,7 / 84,8 / 82,2 / 84,7 → Giỏi, 44,2 → Cần luyện thêm; mốc sai thứ tự → 400; xem PDF lớp.
**Thay đổi hợp đồng API**: contract.66.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-19 · BE-XUAT-BAO-CAO-KHOA · Xuất bản tổng kết khoá học PDF / CSV (contract.65)

**Đã làm** (nhánh `feature/BE-XUAT-BAO-CAO-KHOA`; Hoàng 19/12: làm thêm xuất báo cáo cấp độ khoá học): `CourseService.ExportReportAsync` + `GET /courses/{id}/report/file` — dùng chung số liệu với `ReportAsync` (`BuildReportAsync` giữ thêm ma trận tiến độ từng lớp). `CourseReportWriter`: PDF ô tổng cả khoá, bảng các lớp, xếp loại theo lớp, học viên từng lớp (bản của giảng viên ghi chỉ gồm lớp mình); CSV mỗi dòng một học viên × một lớp. Phần vẽ bảng PDF tách khỏi `ClassReportWriter` thành `Results/ReportSheet` dùng chung. Audit `RESULTS_EXPORTED` đối tượng COURSE. Không đổi CSDL.
**Kiểm tra**: build 0 warning; test 511/511 (1 mới: PDF, CSV TM 3 dòng / giảng viên 2 dòng, học viên 403); format sạch. Postgres dev: Khoá chung TM PDF 200, CSV 6093 dòng; giảng viên CSV 6057 dòng; format lạ 400, khoá lạ 404, không token 401; xem PDF giảng viên bằng pdftoppm.
**Thay đổi hợp đồng API**: contract.65.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-19 · BE-BO-PHAN-NHOM · Bộ phận nhóm không cần vị trí, chức năng

**Đã làm** (nhánh `feature/BE-BO-PHAN-NHOM`; Hoàng 19/12: Bánh xe gồm 4 bánh con thì học viên tương tác với bánh con, nhóm cha không cần chấm / thông tin): `VehicleRules.IsGroup` = bộ phận không gán mảnh và có bộ phận con. `ComponentIssues` (readiness, đưa vào sử dụng) và `EnsureTexts` bỏ qua vị trí / chức năng của nhóm. Bộ phận cha có mảnh riêng vẫn phải đủ chữ. Unity (`/main/develop/FIX-bo-phan-nhom`) bỏ chấm và tiến độ của nhóm; Web (`feature/WEB-BO-PHAN-NHOM`) bỏ nhắc ô thiếu, chấm của nhóm.
**Kiểm tra**: test 510/510 (1 mới: nhóm không mảnh không bị báo thiếu chữ, bộ phận con vẫn bị); format sạch. Không đổi CSDL.
**Thay đổi hợp đồng API**: không (đổi luật readiness).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-18 · BE-CACH-SU-DUNG-XE · "Cách sử dụng" ở bảng Tổng quan là cách dùng xe thật

**Đã làm** (nhánh `feature/BE-CACH-SU-DUNG-XE`; Duy 18/12: mục Cách sử dụng đang ghi cách bấm phím trong bản mô phỏng, phải là cách dùng xe; đồng bộ với Unity): Unity sửa mục Usage của tong_quan ở 5 danh mục Tìm hiểu xe (`/main/develop/FIX-cach-su-dung-xe`); `ReferenceData.VehicleComponents.cs` sinh lại bằng `tools/vehicle-components` (chỉ đổi 5 dòng Tổng quan). Migration `CachSuDungXe`: đổi `vehicles.overview.usage` của 5 xe / thiết bị có sẵn chỉ khi chữ còn đúng bản seed cũ (Training Manager đã sửa thì giữ); Down trả lại.
**Kiểm tra**: build 0 warning; test 509/509; format sạch; `has-pending-model-changes` sạch. Postgres dev: migration chạy, 5 xe có chữ mới.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-18 · BE-CHAM-XE-CO-SAN · Chấm bộ phận của 5 xe / thiết bị có sẵn (contract.64)

**Đã làm** (nhánh `feature/BE-CHAM-XE-CO-SAN`; Duy 18/12: tiếp chấm cho các bộ phận và xe khác — chọn 5 xe có sẵn): `SetAnchorAsync` nhận cả xe / thiết bị có sẵn; hộp bao model lấy từ `BuiltInModels` (số Unity xuất từ cảnh Tìm hiểu: F16D, F4D, TOWBAR_HYDRO, TOWBAR_AERO, DOLLY_5FT). Gói Unity vốn đã có `anchor` của bộ phận trong `vehicles` / `equipment`. Không đổi CSDL.
**Kiểm tra**: build 0 warning; test 509/509 (1 mới: đặt chấm F16D, ngoài hộp → 400, xoá → null); format sạch. Postgres dev + Web nhánh WEB-CHAM-XE-CO-SAN: kéo chấm bánh xe F16D → lưu [1.131, 0.483, 0.139], Về chỗ tự động → null.
**Thay đổi hợp đồng API**: contract.64.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-18 · BE-CHAM-BO-PHAN · Chấm của bộ phận ở màn Tìm hiểu đặt tay (contract.63)

**Đã làm** (nhánh `feature/BE-CHAM-BO-PHAN`; Duy 18/12: bật hiện cho học viên mà chọn bộ phận cha thì học viên nhìn vào đâu — cần chấm như Unity, kéo trên Web, chỉ trong vùng cho phép): cột `vehicle_components.anchor` (migration `ChamBoPhan`, chỉ thêm cột); `SetAnchorAsync` + `PUT /vehicles/{id}/components/{componentId}/anchor` — chỉ xe / thiết bị tự thêm, 3 số hữu hạn, nằm trong hộp bao model đang dùng nới 0,5 m (không có dữ liệu lưới nên Web lo phần bám mặt mảnh), null = tự tính; audit; báo Unity đang mở tải lại. `VehicleComponent.anchor`, gói Unity `hasAnchor` / `anchor` (JsonUtility không đọc null).
**Kiểm tra**: build 0 warning; test 508/508 (2 mới: đặt rồi xoá chấm, gói Unity mang theo; ngoài model / thiếu toạ độ → 400, bộ phận lạ → 404); format sạch; `has-pending-model-changes` sạch. Postgres dev: migration chạy; Web kéo chấm → lưu [1.051, 0.863, -2.949], Về chỗ tự động → null.
**Thay đổi hợp đồng API**: contract.63.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-18 · BE-XEM-TRUOC-MODEL · Đọc thử model trước khi tạo xe / thiết bị (contract.62)

**Đã làm** (nhánh `feature/BE-XEM-TRUOC-MODEL`; Duy 18/12: thêm thiết bị thì load cấu trúc model hiện ngay ở hộp thoại, catch tất cả exception): `InspectModelAsync` + `POST /vehicles/models/inspect` — đọc file như lúc tải lên (cùng giới hạn 50 MB, 400.000 tam giác, ảnh, luật P_) nhưng không lưu; trả bộ phận, clip, số tam giác, số mảnh, lỗi, cảnh báo. File rỗng / quá cỡ / hỏng trả 200 kèm `errors`. `GlbReader.Read` trước chỉ bắt vài loại exception khi đọc JSON / BIN, giờ bắt mọi exception thành "File GLB bị hỏng" (cả lúc tải lên thật). Không đổi CSDL.
**Kiểm tra**: build 0 warning; test 506/506 (5 mới: đọc moóc mẫu ra 4 bộ phận + clip và không lưu gì; file rỗng, rác, cắt đôi → lỗi; 300 lần sửa byte ngẫu nhiên trong file tốt không ném lỗi); format sạch.
**Thay đổi hợp đồng API**: contract.62.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-18 · BE-AN-BO-PHAN-MOI · Bộ phận lấy từ model ẩn sẵn với học viên (contract.61)

**Đã làm** (nhánh `feature/BE-AN-BO-PHAN-MOI` tách từ `feature/BE-MOT-HOAT-DONG-CLIP` — merge sau #279; Duy 18/12 chọn cách B: không muốn học viên xem bộ phận nào thì không phải điền chữ cho bộ phận đó, bộ phận mới ẩn sẵn): "Lấy cấu trúc" tạo bộ phận mới ở trạng thái RETIRED (ẩn với học viên); bộ phận đã có giữ trạng thái. `VehicleRules.EnsureTexts` bỏ qua bộ phận đang ẩn (kể cả do cha ẩn) của xe tự thêm, kể cả khi xe đang dùng. `SetComponentStatusAsync` ACTIVE bật luôn các cấp cha đang ẩn (không thì học viên vẫn không thấy), audit ghi tên các cha bật kèm; xe đang dùng mà bộ phận bật lên thiếu chữ → 422 `VEHICLE_INCOMPLETE`. Câu thiếu bộ phận: "Chưa bật bộ phận nào cho học viên xem". Không đổi CSDL.
**Kiểm tra**: build 0 warning; test 501/501 (3 mới: ẩn sẵn + chỉ thiếu "bật bộ phận"; bật con bật cha, chỉ bộ phận hiện mới đòi chữ, điền đủ thì sẵn sàng; xe đang dùng lưu chữ trống cho bộ phận ẩn được, bật lên thiếu chữ → 422); format sạch.
**Thay đổi hợp đồng API**: contract.61 (chỉ đổi hành vi).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-18 · BE-MOT-HOAT-DONG-CLIP · Một clip một hoạt động nháp

**Đã làm** (nhánh `feature/BE-MOT-HOAT-DONG-CLIP`; Duy 18/12: nâng hạ là một anim thì để một hoạt động): "Lấy cấu trúc" sinh cho bộ phận có clip **một** hoạt động "Mở và đóng …" / "Nâng và hạ …" gồm hai bước STATE (100 rồi 0, nghỉ 0,8 giây giữa hai bước) thay cho hai hoạt động "Mở …" / "Đóng …". Lấy lại cấu trúc: bộ phận còn đúng cặp nháp cũ (tên chưa sửa, ghi chú nháp, mỗi cái một bước) thì xoá cặp đó, thêm hoạt động mới; bộ phận đã sửa thì giữ. Unity vốn nhớ mức trạng thái qua các bước (`CustomVehicleAssembler`) nên không phải sửa. Không đổi CSDL.
**Kiểm tra**: build 0 warning; test 498/498 (1 mới: thay cặp cũ); format sạch.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-17 · BE-XOA-VINH-VIEN-XE · Xoá vĩnh viễn xe / thiết bị trong thùng rác (contract.60)

**Đã làm** (nhánh `feature/BE-XOA-VINH-VIEN-XE`; Duy 17/12: thêm nút xoá vĩnh viễn trong thùng rác xe): `VehicleAuthoringService.PurgeAsync` + `DELETE /vehicles/{id}/purge`: chỉ phương tiện tự thêm đã ở thùng rác; dùng chung đường xoá bản nháp (`RemoveAsync`: gỡ model đang dùng, xoá phương tiện — bộ phận, hoạt động, bản model theo cascade —, xoá thư mục GLB sau khi ghi CSDL). Audit `VEHICLE_PURGED`. Không đổi CSDL.
**Kiểm tra**: build 0 warning; test 497/497 (1 mới); format sạch. Postgres dev + Web: tạo moóc thử có GLB, ngừng dùng → thùng rác → Xoá vĩnh viễn: 204, xe và bản model mất khỏi CSDL, thư mục GLB bị xoá, audit `VEHICLE_PURGED`; chưa ở thùng rác → 422.
**Thay đổi hợp đồng API**: contract.60.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-17 · BE-THUNG-RAC-XE · Thùng rác xe / thiết bị tự thêm (contract.59)

**Đã làm** (nhánh `feature/BE-THUNG-RAC-XE`; Duy 17/12: xe / thiết bị đã ngừng dùng thì xoá được, xoá vào thùng rác, khôi phục được và khôi phục ra vẫn ngừng dùng):
- `vehicles.deleted_at` (migration `ThungRacXe`, chỉ thêm cột). Repository `ListVehiclesAsync` mặc định bỏ phương tiện trong thùng rác, `trash: true` chỉ lấy thùng rác.
- `CatalogService.TrashVehicleAsync` / `RestoreVehicleAsync`: chỉ phương tiện tự thêm (UPLOADED) đang RETIRED; 5 phương tiện có sẵn gắn kịch bản nên không xoá; bản nháp vẫn xoá hẳn bằng `DELETE`. Giữ model, bộ phận, hoạt động. Khôi phục đặt lại RETIRED. Audit `VEHICLE_TRASHED`, `VEHICLE_RESTORED`.
- `VehicleRules.EnsureNotTrashed`: dùng lại (`/status`) và đưa vào sử dụng (`/publish`) khi còn trong thùng rác → 422. Người không phải Training Manager xem phương tiện trong thùng rác → 404, danh sách thùng rác rỗng.
**Kiểm tra**: build 0 warning; test 496/496 (3 mới); format sạch; `has-pending-model-changes` sạch. Postgres dev: migration chạy; moóc tự thêm (tạm đặt RETIRED rồi trả lại DRAFT) xoá 200 → biến khỏi danh sách, có ở `?trash=true`; giảng viên 403 khi xoá, thùng rác rỗng, xem 404; không token 401; thiết bị có sẵn 422; dùng lại khi trong thùng rác 422; khôi phục 200 RETIRED; khôi phục lần hai 422; `/openapi/v1.json` có 2 đường dẫn + tham số `trash`.
**Thay đổi hợp đồng API**: contract.59.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-16 · BE-CLIP-TRANG-THAI · Bộ phận lấy từ model, hoạt động STATE (contract.58)

**Đã làm** (nhánh `feature/BE-CLIP-TRANG-THAI`; plan `_handoff/Plan_ClipTrangThai_PhuongTien.md` giai đoạn 1; Duy 16/12: chuyển động làm sẵn trong Blender, Web chỉ ghép quy trình; bộ phận về tư thế nghỉ sau hoạt động; quy ước chỉ áp cho model tải lên mới; Tô sáng / Nhãn chữ bỏ khỏi danh sách chọn nhưng dữ liệu cũ vẫn đọc được):
- `GlbReader.Parts`: node `P_<mã>` là bộ phận, `extras.agvs` (kind door / lever / pin / light / wheel / group / static, name, axis, color); cha = node P_ gần nhất phía trên, mảnh thuộc node P_ gần nhất; clip trùng mã là clip trạng thái (chỉ động trong bộ phận, bắt đầu giây 0). Luật và câu báo lỗi theo bản thử `structure.mjs`, trừ mã tối đa 32 ký tự (cột `vehicle_components.code`) thay vì 40. Lỗi chặn tải lên; model không có node P_ thì không có bộ phận, không lỗi.
- Migration `ClipTrangThai`: `vehicle_models.parts` (jsonb, mặc định `[]`), `vehicle_components.rig` (jsonb), dòng `action_types` STATE (id 9). Chỉ thêm.
- `ExtractStructureAsync` + `POST /vehicles/{id}/structure/extract`: khớp theo mã — tạo mới (khoá = mã, khu vực EXTERIOR, chữ để trống), đã có thì cập nhật rig / mảnh / cha, giữ chữ; bộ phận chưa có hoạt động thì thêm hoạt động nháp (có clip: "Mở / Đóng …" STATE 100 / 0; bánh xe SPIN theo trục; đèn LIGHT bật). Mảnh đang thuộc bộ phận tự soạn khác → 422.
- STATE: tham số `component` chỉ nhận bộ phận có clip trong model đang dùng; máy chủ ghi kèm `clip` nên kiểm thiếu animation khi đổi model, bỏ khỏi gói Unity, thời lượng dùng chung đường của CLIP.
**Kiểm tra**: build 0 warning; test 492/492 (9 mới: đọc cây bộ phận, model không theo quy ước, 11 luật lỗi; lấy cấu trúc hai lần không nhân đôi và giữ chữ, đổi model báo bộ phận thiếu, model không có P_ → 422, file sai quy ước → 400, STATE chỉ nhận bộ phận có clip + HIGHLIGHT / LABEL không chọn được); format sạch; `has-pending-model-changes` sạch. Postgres dev: migration chạy, 5 xe / thiết bị có sẵn so trước / sau migration giống hệt (bộ phận, thông số, Tổng quan); tải `Mooc_hang_quy_uoc.glb` → 14 bộ phận; lấy lần 1 tạo 14 + 16 hoạt động nháp, lần 2 cập nhật 14, không thêm; không token 401, xe có sẵn 422, xe không có 404. Chưa chạy redocly lint (máy không có sẵn).
**Còn lại**: Web (GĐ2), Unity STATE (GĐ3), bộ Blender + tài liệu (GĐ4, đổi mã tối đa 32 ký tự ở `structure.mjs`).
**Thay đổi hợp đồng API**: contract.58.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-16 · BE-XOA-BAN-PHAT-HANH · Thùng rác bản phát hành: xoá, khôi phục, xoá vĩnh viễn (contract.57)

**Đã làm** (nhánh `feature/BE-XOA-BAN-PHAT-HANH`; Duy 16/12: VPS đầy dần vì gói cũ, cần xoá trên Web nhưng chỉ bản không dùng, qua thùng rác trước):
- `client_releases` thêm `deleted_at` (trong thùng rác), `purged_at` (đã xoá vĩnh viễn — giữ dòng cho số lượt tải và nhật ký). Migration `ThungRacBanPhatHanh`, chỉ thêm cột.
- Xoá: bản không PUBLISHED → thùng rác, file còn nguyên; khôi phục về lịch sử. Xoá vĩnh viễn chỉ từ thùng rác: xoá file gói (và thư mục phiên bản nếu trống) trên máy chủ.
- Lịch sử không hiện bản trong thùng rác; rollback bỏ qua bản trong thùng rác và đã xoá. Bản đã xoá vĩnh viễn → 404 ở mọi chỗ, tải về 404.
- Nhật ký `RELEASE_TRASHED`, `RELEASE_RESTORED`, `RELEASE_PURGED`.
**Kiểm tra**: build 0 cảnh báo; test 484/484 (4 mới).
**Thay đổi hợp đồng API**: contract.57.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-15 · BE-DANH-GIA-LOP · Trạng thái lớp, trọng số bài giao, xếp loại trình độ, bản tổng kết lớp (contract.56)

**Đã làm** (nhánh `feature/BE-DANH-GIA-LOP`; hội đồng 12/12 — Thầy Phương: trạng thái lớp, báo cáo tổng kết lớp; Thầy Lâm: phân loại trình độ theo thời gian; Thầy Nhàn: trọng số bài tập; Duy 15/12 chốt 4 mức xếp loại):
- Lớp có thêm PLANNED (sắp mở: nhận học viên, vào bằng mã, chưa giao bài) → ACTIVE (`POST /classes/{id}/start`) → ARCHIVED; kết thúc rồi mở lại được (`/reopen`, khoá phải đang mở). Tạo lớp có `planned`.
- Bài giao có `weight` 1 – 10 (mặc định 1): điểm trung bình học viên, lớp, khoá tính theo trọng số.
- Xếp loại `ProficiencyLevel` (Giỏi / Khá / Trung bình / Cần luyện thêm) từ điểm và % thời gian làm so với thời gian ước tính (tổng `durationSec` các giai đoạn; phiên cũ lấy từ lúc bắt đầu tới kết thúc). Mốc ở 5 dòng `LEVEL_*` của score_rules, Training Manager chỉnh ở W-06 (`ScoringSettings.levels`). Tính lúc đọc, không lưu: đổi mốc thì kết quả cũ xếp lại theo mốc mới. Xếp loại học viên trong lớp = trung bình có trọng số xếp loại các bài đã làm (Giỏi 3 … Cần luyện thêm 0, làm tròn); bài đã đóng / quá hạn không cho trễ mà chưa làm tính Cần luyện thêm (Duy 15/12 nới: trượt một bài không đánh thẳng xuống Cần luyện thêm).
- Có ở: dòng W-12, chi tiết phiên, ô tiến độ lớp, hàng học viên, `ClassProgress.summary` (tổng kết lớp), báo cáo khoá (`levels` cả khoá và từng lớp).
- `GET /classes/{id}/report?format=PDF|CSV`: bản tổng kết lớp (ô tổng, học viên có xếp loại, bài giao); CSV kèm điểm từng bài.
- Migration `XepLoaiTrongSoBaiGiao`: thêm `class_exercises.weight` + ràng buộc 1 – 10, thêm 5 dòng score_rules. Chỉ thêm.
- Dữ liệu demo: thời gian làm trải quanh thời gian ước tính theo trình độ học viên (trước chỉ khoảng 50%), giai đoạn ghi thời gian riêng.
**Kiểm tra**: test 480/480 (10 mới); format sạch; seed demo lại: % thời gian 62 – 109 (trung vị 85), lớp nào cũng đủ 4 mức.
**Thay đổi hợp đồng API**: contract.56.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-15 · BE-VEHICLE-DRAFT · Bản nháp để trống vị trí, chức năng; câu báo lỗi gọi đúng "xe" / "thiết bị" (contract.55)

**Đã làm** (nhánh `feature/BE-VEHICLE-DRAFT-ten-goi`; plan `_handoff/Plan_GiaoDien_SoanPhuongTien_Web.md` giai đoạn A và phần Backend của C; Duy chốt 15/12):
- `VehicleRules.EnsureTexts`: vị trí, chức năng của bộ phận chỉ bắt buộc khi đang dùng hoặc có sẵn; `ComponentIssues` kiểm lại lúc đưa vào sử dụng / dùng lại.
- `VehicleRules.NounOf`: "Xe" hay "Thiết bị" theo nhóm của loại. Không còn gọi dolly, moóc là "phương tiện" trong câu báo lỗi; trích dẫn giáo trình giữ nguyên văn.
**Kiểm tra**: test 470/470 (2 mới); format sạch. Không có migration.
**Thay đổi hợp đồng API**: contract.55.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-14 · BE-VEHICLE-CRUD · Thêm phương tiện mới bằng dữ liệu: model GLB, cây bộ phận, hoạt động (contract.54)

**Đã làm** (nhánh `feature/BE-VEHICLE-CRUD-phuong-tien`; nhận xét hội đồng 12/12 điểm 2: component → sub component → action (param), ERD động; plan `_handoff/Plan_CRUD_PhuongTien_Muc2.md` giai đoạn 1; Duy 14/12: xe mới không cần lái, giữ model cũ trong bản Unity, đếm cả bộ phận con, cây 3 cấp, chưa vào cabin, Training Manager tự đưa vào sử dụng):
- 6 bảng mới + cột mới (migration `VehicleAuthoring`: chỉ thêm, nới `vehicles.code` 16 → 32; lùi migration thì xoá phương tiện tự thêm). Seed 6 loại phương tiện, 8 kiểu chuyển động kèm định nghĩa tham số (khớp `MotionAction` của Unity; thêm `CLIP` chạy animation có sẵn trong GLB).
- `Modules/Vehicles`: `GlbReader` (kiểm và đọc GLB), `VehicleRules` (luật cây, mảnh, điều kiện sử dụng), `MotionParams` (kiểm tham số theo định nghĩa), `VehicleAuthoringService`, kho file `LocalVehicleModelStorage`. `CatalogService` nhận bộ phận con + mảnh cho phương tiện tải lên; 5 phương tiện có sẵn giữ luật cũ.
- Thay model: bản sau không tự dùng ngay; thiếu mảnh đang dùng thì phải gán lại tên (`renames`), học viên vẫn dùng bản cũ tới lúc đó.
- `/client/content.customVehicles` nằm trong hash; đưa vào sử dụng / sửa thì báo SSE `catalog`.
- Triển khai: volume `vehicle-models-data`, README cách sao lưu.
**Phát hiện**: F16D vẽ 352.226 tam giác (giai đoạn 0 ghi 325.146 vì đếm mỗi lưới một lần) nên giới hạn là 400.000, không phải 350.000.
**Kiểm tra**: build 0 warning; test 468/468 (27 mới); format sạch. Postgres (bản sao CSDL dev): migration chạy, 42 phép kiểm gọi API thật (cả CSDL trống), lùi rồi tiến migration: giảng viên 403, không token 401, nháp ẩn với giảng viên / học viên, WebP và file 51 MB / 70 MB 400, moóc Draco 151 KB 0,1 giây, F16D 39 MB 0,6 giây, Unity nhận sự kiện khi đưa vào sử dụng, học viên tải GLB khớp SHA-256, Range 206, ETag 304, sửa đè 409, thay model thiếu mảnh 422, xoá nháp đủ dữ liệu 204, 2 xe + 3 thiết bị + 31 kịch bản cũ giữ nguyên.
**Còn lại**: Web (giai đoạn 2), Unity (giai đoạn 3), chuyển 5 phương tiện cũ sang dữ liệu (giai đoạn 4).
**Thay đổi hợp đồng API**: contract.54.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-14 · BE-COURSES · Thực thể Khoá học, lớp bắt buộc thuộc khoá, báo cáo khoá (contract.53)

**Đã làm** (nhánh `feature/BE-COURSES-khoa-hoc`; nhận xét hội đồng 12/12 điểm 5 + 6; Duy 14/12: chỉ Training Manager quản lý khoá, khoá có thể gồm F4D và F16D, giảng viên vẫn giao từng bài, lớp bắt buộc thuộc một khoá, lớp cũ gom vào khoá chung):
- Bảng `courses` + `classes.course_id` (migration `Courses`: thêm cột với giá trị mặc định = "Khoá chung" nên mọi lớp đang có tự vào khoá này, rồi mới gắn khoá ngoại). Entity `Course`, enum `CourseStatus`.
- `CourseService`: danh sách (đếm lớp, lớp đang hoạt động, học viên khác nhau), tạo / sửa (mã chữ hoa, trùng mã / tên → 409, ngày kết thúc trước ngày bắt đầu → 400, Khoá chung không đổi mã), kết thúc / mở lại (đã ở trạng thái đó → 422), báo cáo khoá. Audit `COURSE_SAVED`.
- Lớp: tạo bắt buộc `courseId` của khoá đang mở; sửa có thể chuyển khoá; danh sách lọc `courseId`; DTO lớp, `/me/classes`, `/client/exercises` (bài giao) có khoá.
- Seed demo: K17 (kết thúc), K18, K19 — lớp demo vào khoá theo tên.
**Kiểm tra**: build 0 warning; test 441/441 (3 mới: báo cáo khoá TM / giảng viên + số liệu, quản lý khoá chỉ TM + trùng + kết thúc / mở lại + Khoá chung, lớp bắt buộc khoá đang mở + chuyển khoá + lọc); format sạch; redocly không thêm lỗi. Postgres dev: migration chạy, 27 lớp cũ vào Khoá chung; giảng viên tạo khoá 403, TM tạo 201, trùng mã 409, lớp không khoá 400, khoá đã kết thúc 422, báo cáo Khoá chung 27 lớp 0,8 s, giảng viên chỉ thấy 24 lớp của mình. CSDL trống: seed demo tạo đủ 4 khoá (CHUNG 0 lớp, K17 kết thúc 1, K18 2, K19 2).
**Thay đổi hợp đồng API**: contract.53.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-13 · BE-WEIGHTS · Trọng số giai đoạn + hệ số nhóm lỗi do Training Manager chỉnh (contract.52)

**Đã làm** (nhánh `feature/BE-WEIGHTS`; nhận xét hội đồng 12/12: trọng số và điểm đánh giá theo giai đoạn, Training Manager chỉnh ảnh hưởng quy tắc chấm điểm; Duy 13/12 chọn hướng: Training Manager đặt khung, người soạn chọn trong khung, gắn vào phiên bản bài):
- Bảng `scoring_weights` (lệch ERD có chủ ý, thêm dòng là thêm trọng số): hệ số 4 nhóm lỗi An toàn / Quy trình / Kỹ năng lái / Thời gian (mặc định 1, khoảng 0,5 – 2) + dòng STAGE (trọng số giai đoạn mặc định 1, khoảng 1 – 5). `score_rules.group_key` = nhóm của loại lỗi (`MistakeGroups.Of`). `exercise_stages.weight`, `exercise_versions.group_weights` (bản chụp hệ số nhóm lúc lưu). Migration `ScoringWeights` (chỉ thêm cột / bảng, ghi nhóm cho score_rules, không đụng điểm trừ đã chỉnh).
- Chấm (`SessionScorer`): điểm trừ thật = điểm trừ của quy tắc × hệ số nhóm của phiên bản (làm tròn, tối đa 100); điểm bài = trung bình có trọng số các giai đoạn (giai đoạn chưa làm 0, lỗi Nguy hiểm → 0 như cũ). Mặc định mọi hệ số 1 → điểm giống trước.
- Soạn bài: `stages[i].weight` trong khoảng của Training Manager (bỏ trống = mặc định); mức độ quy tắc tính từ điểm trừ thật; nhân bản giữ trọng số và bản chụp. API trả `weightedPenalty`, `group`, `groupWeights`.
- `GET/PUT /score-rules` thêm `groups`, `stageWeight`; lưu hệ số nhóm thì bài định sẵn lên phiên bản mới ngay (`ContentSeedService.SeedAsync`), bài khác giữ phiên bản cũ (BR-20). So sánh bài định sẵn tính mức độ mong đợi theo hệ số hiện hành (không lên phiên bản thừa).
- W-13: `SessionDetail.groupWeights`, `plannedStages[].weight`.
- Đưa bài định sẵn lên phiên bản mới sau `PUT /score-rules` chạy với `CancellationToken.None`: trước đó trình duyệt ngắt ở giây 15 thì việc dừng giữa chừng (41 bài mất ~20 giây), phần còn lại dồn sang lần lưu sau.
**Kiểm tra**: build Release 0 warning; test 438/438 (4 mới: trung bình có trọng số 90·70·80 với 1:2:3 = 78 chưa đạt, hệ số An toàn ×1,5, cài đặt lưu / từ chối ngoài khoảng, soạn bài trọng số + bản chụp); format sạch; redocly không thêm lỗi. Postgres dev: migration chạy, khởi động không tạo phiên bản thừa; `AGVS.CT-Duy` PUT An toàn 1,5 → 200, 41 bài định sẵn lên phiên bản mới, EX05-F16D quá tốc 10 → 15 Rất nặng; hệ số 3 → 400 `groups[0].weight`; đã trả hệ số về 1.
**Thay đổi hợp đồng API**: contract.52.
**Ảnh hưởng Agent-Rules**: 01 §8, 03.

### 2026-12-12 · BE-CLASS-PROGRESS · Tiến độ lớp: học viên × bài giao (contract.51)

**Đã làm** (nhánh `feature/BE-CLASS-PROGRESS`; nhận xét hội đồng 12/12: giảng viên chưa thấy học viên đã làm những bài nào, tổng bao nhiêu): `GET /classes/{classId}/progress` (`ResultService.GetClassProgressAsync`, quyền như W-12: giảng viên lớp mình, Training Manager mọi lớp). Cột = bài giao chưa huỷ của lớp (cũ trước) kèm số học viên đã làm / đạt, điểm trung bình; hàng = học viên của lớp (theo họ tên) kèm đã làm / đạt trên số bài giao, điểm trung bình, lần làm gần nhất, số bài học / luyện tập tự làm ngoài lớp (chỉ đếm, không lộ điểm); ô dùng lại `ClassRowsAsync` của W-12 (lượt của bài giao, điểm theo cách lấy điểm). Lớp chưa giao bài vẫn liệt kê học viên. Repo thêm `GetClassNameAsync`. Không đổi CSDL.
**Kiểm tra**: build Release 0 warning; test 434/434 (3 mới: ma trận + tổng hàng / cột + tự luyện chỉ đếm, quyền 403 / 404, lớp chưa giao bài); format sạch. Postgres dev (dữ liệu demo): `AGVS.TM-Hoang` lớp K18-B → 200, 4 bài × 20 học viên; không token 401, lớp lạ 404.
**Thay đổi hợp đồng API**: contract.51.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-10 · BE-SEED-FIX · Bài định sẵn không lên phiên bản mới mỗi lần khởi động

**Đã làm** (nhánh `fix/BE-SEED-phien-ban-lap`; Duy 10/12): seed so quy tắc bài định sẵn với mẫu theo cả mức độ, nhưng mẫu (`RuleTemplates.Build`) chỉ coi COLLISION_CRITICAL là Nguy hiểm trong khi `ExerciseService` lưu mức độ theo cờ `critical` của score_rules (9 loại Nguy hiểm) → UNSAFE_OPERATION, LEAVE_SEAT_RUNNING, STOP_POSITION_FAIL… luôn lệch (Serious ≠ Critical), mỗi lần khởi động 40 bài định sẵn lên phiên bản mới (local: Tractor-01 v8 → v9 → v10). Sửa: `ContentSeedService` đọc cờ Nguy hiểm từ `ISettingsRepository.ListScoreRulesAsync` và truyền vào `RuleTemplates.Build(…, critical)`; `Rules(...)` mặc định dùng `ReferenceData.AlwaysCriticalRules`.
**Kiểm tra**: test 430 + 1 (quy tắc bài định sẵn có mức độ như lúc lưu; không có bản sửa thì test này hỏng) = 431 passed; chạy Backend local hai lần liền: không còn log "bài định sẵn có phiên bản mới". Bản đã tăng trước đó giữ nguyên (BR-20).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-10 · BE-EX-VERSION · Số phiên bản ở danh sách bài (contract.50)

**Đã làm** (nhánh `feature/BE-EX-so-phien-ban`; Duy 10/12: xem được phiên bản ở W-07 và W-08): `ExerciseSummaryDto` thêm `VersionNumber` (phiên bản đang hiện ở dòng, cùng phiên bản với `Status`) và `CurrentApprovedVersionNumber` (bản đã duyệt hiện hành). Không đổi database. W-08 dùng `GET /exercises/{id}/versions` có sẵn.
**Kiểm tra**: test 429 + 1 (bài có v1 READY + v2 DRAFT ghi 2 / 1; bài chưa duyệt ghi 1 / null) = 430 passed.
**Thay đổi hợp đồng API**: contract.50.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-10 · BE-ASSIGN · Giao bài chọn được phiên bản đã duyệt (contract.49)

**Đã làm** (nhánh `feature/BE-ASSIGN-phien-ban`; Duy 10/12: giao được bản cũ hơn nếu bản đó đã được Training Manager duyệt — v1 duyệt + v2 duyệt thì hiện cả hai; v1 bị trả lại + v2 duyệt thì chỉ v2):
- `AssignExerciseRequest.VersionId` (tuỳ chọn). Có thì phải là phiên bản của đúng bài (khác → 400 VALIDATION_FAILED, field `versionId`) và đang READY / PUBLISHED (RETURNED, DRAFT, PENDING, RETIRED → EXERCISE_NOT_READY, MSG-55); không có thì giữ cách cũ: bản hiện hành (BR-20).
- Quyền theo phiên bản được chọn: giảng viên giao phiên bản của bài mình hoặc phiên bản PUBLISHED của người khác (403). Khoá (lớp, phiên bản) giữ nguyên: một lớp có thể có v1 và v2 của cùng bài, giao lại đúng phiên bản đang mở → 409.
**Kiểm tra**: test 422 + 7 (giao v1 cũ + v2 hiện hành cho cùng lớp, trùng v1 → 409; bản RETURNED / DRAFT / PENDING / RETIRED → EXERCISE_NOT_READY; phiên bản bài khác → 400; giảng viên không giao bản chưa đăng của người khác) = 429 passed; build Release -warnaserror sạch; format sạch.
**Thay đổi hợp đồng API**: contract.49.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-10 · BE-DOCS · Sơ đồ và PDF report bản cuối 10/12

**Đã làm** (nhánh `feature/BE-DOCS-so-do-report`; Duy 10/12: rà report như hội đồng, repo phải khớp tài liệu nộp):
- `docs/diagrams`: ERD Logical / Physical (thêm cột `overview` jsonb, `location` varchar(500)), use case (nhãn Trainee, ellipse rộng hơn), activity WF-01..04 và state machine Figure 47–58 thay bằng bản draw.io đã sửa trong report (hết chữ đè / mất chữ). Conceptual ERD không đổi.
- Bỏ `docs/diagrams/sdd/mermaid`: bản 07/11 đã lệch draw.io (vd. Training Manager nộp bài giờ chờ Training Manager khác duyệt); report SDD giờ chỉ dẫn tới `docs/diagrams/sdd`.
- `docs/reports`: PDF + text của Report 1–5 và Tracking xuất lại từ bản 10/12 (bìa December 2026, phiên bản 1.0.25 / contract 48 / launcher 1.0.1, Unit Test 135/135 passed), thêm Report 6; README theo bản cuối.
**Kiểm tra**: chỉ đổi tài liệu, không đổi code; `dotnet test tests/AGVS.BLL.Tests` trên `main` 7879464: 422 / 422 passed (dùng để điền 40 ca EXV / CLS / SES của Unit Test).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-10 · BE-SEC · Ghim Microsoft.Bcl.Cryptography 10.0.16 (lỗ hổng DoS của .NET)

**Đã làm** (nhánh `fix/BE-SEC-bcl-cryptography`; CI ngày 10/12 đỏ ở `dotnet restore`: NU1903 với `TreatWarningsAsErrors`): `Microsoft.IdentityModel.Tokens` 8.23.0 kéo theo `Microsoft.Bcl.Cryptography` 10.0.2, dính GHSA-jhxf-6qff-p2jg (CVE-2026-128145, DoS, High; vá ở 10.0.16). `AGVS.BLL.csproj` ghim `Microsoft.Bcl.Cryptography` 10.0.16, cùng cách đã làm với `System.Security.Cryptography.Pkcs`. Dockerfile restore với cùng cấu hình nên bản build trên VPS cũng cần bản vá này.
**Kiểm tra**: `dotnet restore` sạch; `dotnet build -c Release -warnaserror` 0 cảnh báo; `dotnet format --verify-no-changes` sạch; test 422 / 422 passed; `dotnet list package --include-transitive --vulnerable`: không còn package có lỗ hổng.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-09 · BE-CLIENT · Ngày tạo / sửa / giao của bài cho Unity (contract.47)

**Đã làm** (nhánh `feature/BE-CLIENT-ngay-bai-tap`; Duy 09/12: danh sách bài trong Unity (Bài tập tự soạn…) cần sắp theo ngày mới nhất): `ClientExerciseDto` thêm `CreatedAt`, `UpdatedAt` (của bài — lần sửa / nộp / duyệt gần nhất) và `AssignedAt` (bài giao: lúc lớp giao). Chỉ thêm field.
**Kiểm tra**: test 417 + 1 kiểm (bài giao có `assignedAt`, ngày tạo / sửa đúng); format sạch.
**Thay đổi hợp đồng API**: contract.47.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-09 · BE-CONTENT-PUSH · Chữ Tổng quan của xe, máy chủ đẩy sự kiện đổi nội dung cho Unity (contract.46)

**Đã làm** (nhánh `feature/BE-CONTENT-PUSH`; Duy 09/12: dữ liệu xe / bộ phận sửa trên Web thì Unity cập nhật liền; Hãng sản xuất / hướng dẫn bỏ khỏi Web; chữ Tổng quan sửa được ở cả 5 xe / thiết bị; làm máy chủ đẩy SSE):
- `vehicles.overview` (jsonb, lệch ERD có chủ ý; migration `VehicleOverview`) = 5 mục chữ bảng Tổng quan của màn Tìm hiểu xe (Tác dụng, Vị trí & nhận dạng, Cách sử dụng, Kiểm tra trước ca, Lưu ý an toàn). Seed từ mục `tong_quan` của danh mục Unity (`tools/vehicle-components` sinh `UnityVehicleOverviews`), `VehicleComponentSeedService` chỉ điền khi xe còn trống. `PUT /vehicles/{id}` nhận `overview` (không gửi = giữ, mỗi mục tối đa 1000 ký tự, trống = Unity dùng chữ có sẵn); `VehicleDetail.overview` (có trong `/client/content`, nằm trong hash).
- `IContentChangeNotifier` (singleton, kênh 8 sự kiện / người nghe, bỏ cũ khi đầy): `CatalogService` báo `catalog` sau mỗi lần lưu, `SettingsService` báo `settings`. `GET /client/events` (CLIENT_ACCESS) giữ kết nối Server-Sent Events: `retry: 3000`, `event: content-changed` + `data: {"scope","at"}`, 25 giây một `: ping` (Cloudflare cắt ~100 giây không có dữ liệu); header `X-Accel-Buffering: no` (nginx đã tắt đệm `/api`).
**Kiểm tra**: build 0 warning; test 417/417 (mới: sửa Tổng quan + null giữ nguyên, lưu xe thì báo Unity, 2 test notifier); format sạch. Postgres dev: migration chạy, seed điền Tổng quan 5 xe / thiết bị; SSE 200 `text/event-stream`, PUT xe → sự kiện tới sau 40 ms; không token 401.
**Thay đổi hợp đồng API**: contract.46.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-09 · BE-CRITICAL-TYPES · 7 loại lỗi Nguy hiểm riêng (contract.45)

**Đã làm** (nhánh `feature/BE-CRITICAL-TYPES` tách từ `feature/BE-RULES-dong-bo-unity` — merge sau #226; Duy 09/12: Web hiện đúng mức Unity ghi): score_rules 21 – 27 critical 100 / 100 / 100 — `TOW_ANGLE_LIMIT` gãy cần / góc càng mũi vượt giới hạn, `CHAIN_JACKKNIFE` gập đoàn moóc, `UNDER_AIRCRAFT` đi dưới thân / cánh tàu bay, `HITCH_PIN_MISSING` chạy khi chốt móc chưa cài, `STOP_POSITION_FAIL` đỗ sai chỗ quá thời gian, `LEAVE_SEAT_RUNNING` rời ghế khi máy nổ, `UNSAFE_OPERATION` thao tác nguy hiểm khác. Unity gửi khi lỗi thường ở mức Nghiêm trọng (`MistakeTypes.Resolve`). Bắt buộc trong `rule_options` của 30 kịch bản theo lỗi bài học Unity có thể ghi (như COLLISION_CRITICAL); `RuleTemplates` có mẫu; `ReferenceData.AlwaysCriticalRules` — W-06 không bỏ cờ critical được (cả va chạm tàu bay, ra ngoài khu vực); dữ liệu demo không bốc ngẫu nhiên các lỗi này. Duy 09/12: không nhường tàu bay / người là lỗi Nặng (Unity hạ mức), chỉ va chạm mới Nguy hiểm. Migration `ScoreRulesLoaiLoiNguyHiem`: InsertData score_rules + SQL nối mục vào rule_options (giữ điểm trừ riêng theo kịch bản).
**Kiểm tra**: test 413/413 (đếm score_rules 17 → 24, 2 ca khoá critical mới); format sạch; `has-pending-model-changes` sạch. Postgres dev: migration chạy, 7 dòng score_rules đúng; S07-F16D bắt buộc thêm TOW_ANGLE_LIMIT, STOP_POSITION_FAIL, UNSAFE_OPERATION; khởi động API "40 bài định sẵn có phiên bản mới", không lỗi.
**Thay đổi hợp đồng API**: contract.45 — `MistakeType` thêm 7 giá trị. **Phát hành Backend trước Unity** (máy chủ cũ từ chối loại lỗi lạ). Web: nhãn + khoá cờ ở W-06.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-09 · BE-RULES (đồng bộ Unity) · Lỗi Unity ghi theo kịch bản đều gắn được trên Portal

**Đã làm** (nhánh `feature/BE-RULES-dong-bo-unity`; Duy 09/12: lỗi có trong Unity thì phải có trên Web và ngược lại): rà cả 31 kịch bản (loại lỗi + mức độ mỗi lần ghi trong bài học Unity, so với `ReferenceData.ScenarioRules`). Thêm tuỳ chọn TOW_ANGLE (gãy cần kéo ≥ 90°, Unity ghi Nghiêm trọng, kết thúc bài) cho S06, S09, S11, S12, S13-F16D và STEP_MISSING (chốt móc chưa cài mà chạy) cho S16, S18-F4D. Migration `ScenarioRulesDongBoUnity` nối thêm mục còn thiếu vào `scenarios.rule_options` bằng SQL — không dùng UpdateData vì ghi đè cả cột làm mất điểm trừ riêng theo kịch bản (BE-PENALTY). Lần khởi động sau các bài định sẵn dùng các kịch bản này lên phiên bản mới (`SyncRulesAsync`).
**Kiểm tra**: test 411/411 (7 ca mới `Loi_Unity_ghi_o_kich_ban_co_trong_quy_tac_cua_kich_ban`); format sạch; `has-pending-model-changes` sạch. Postgres dev: về `ScoreRuleOutOfBounds`, đặt thử penalty 15 cho OVERSPEED của S06 → chạy migration: S06 thêm TOW_ANGLE, giữ penalty 15; 6 kịch bản còn lại có mục mới.
**Còn lại (chờ Duy chốt)**: Unity ghi nhiều loại lỗi ở mức Nghiêm trọng theo tình huống (TOW_ANGLE vượt giới hạn, CHAIN_UNSTABLE gập đoàn, STOP_POSITION đỗ sai 10 s, STEP_ORDER rời ghế khi máy nổ…) trong khi W-06 hiện mức theo điểm trừ (Nặng). Chấm điểm vẫn đúng (`SessionScorer` nâng mức theo client → FAILED, W-13 hiện Nguy hiểm từng lần), chỉ trang cấu hình hiện lệch.
**Thay đổi hợp đồng API**: không (chỉ dữ liệu `Scenario.ruleOptions`).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-09 · BE-CRITICAL · Lỗi Nguy hiểm luôn trừ 100 / 100 / 100

**Đã làm** (nhánh `feature/BE-CRITICAL-diem-tru-100`; Duy 09/12: trên Web tích lỗi là Nguy hiểm thì điểm trừ tự đổi thành 100 100 100): `SettingsService.UpdateScoringAsync` — quy tắc gửi lên có `critical = true` thì lưu mặc định / tối thiểu / tối đa = 100 (`CriticalPenalty`), bỏ qua số client gửi. Web W-06 tự điền 100 khi tích; máy chủ giữ luật cho mọi lời gọi API.
**Kiểm tra**: `dotnet test tests/AGVS.BLL.Tests` 404/404 (mới `Tich_loi_nguy_hiem_thi_diem_tru_luon_100`); format sạch.
**Thay đổi hợp đồng API**: không đổi field; `PUT /score-rules` quy tắc critical luôn lưu 100.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-08 · BE-SCORE-NOTE · Giai đoạn dự kiến trong chi tiết phiên (contract.44)

**Đã làm** (Cao Thành Duy 08/12): `SessionDetailDto.PlannedStages` (`PlannedStageDto`: số giai đoạn, mã kịch bản) — mọi giai đoạn của phiên bản bài, để Web hiện giai đoạn chưa làm và giải thích điểm bài theo contract.43. openapi contract.44.
**Đã kiểm**: `dotnet test tests/AGVS.BLL.Tests` 403/403; `dotnet format --verify-no-changes` sạch.
**Thay đổi hợp đồng API**: contract.44 (thêm field).

### 2026-12-08 · BE-SCORE · Lỗi Nguy hiểm → cả bài 0 điểm, giai đoạn chưa làm tính 0 (contract.43)

**Đã làm** (nhánh `fix/BE-SCORE-loi-nguy-hiem-0-diem`; Lanh 08/12, Duy cho phép; Unity cs:717): `SessionScorer` — phiên bài (luyện tập, giao, demo, chạy thử) có vi phạm mức Critical ở bất kỳ giai đoạn nào thì điểm bài 0; không thì điểm bài = trung bình mọi giai đoạn của phiên bản bài, giai đoạn không có trong bản ghi tính 0. Điểm từng giai đoạn giữ nguyên (xem lại ở W-13). Giai đoạn 0 điểm do trừ nhiều (không phải lỗi Nguy hiểm) vẫn tính bình thường. Lượt học và phiên bỏ (ABORTED 0) không đổi. Điểm cao nhất của enrollment vẫn là điểm cao nhất của một phiên (BR-27).
**Lý do**: trước đây có lỗi Nguy hiểm chỉ FAILED mà điểm vẫn cao, và giai đoạn chưa làm bị bỏ khỏi trung bình — máy chủ trả 70 trong khi Unity hiện 67.
**Kiểm tra**: build Release 0 warning; test 403/403 — mới: ví dụ 4 lượt của Lanh (80,90,80)=83 · (80, Nguy hiểm, chưa làm)=0 · (80,90,0)=57 · (100,70,90)=87 → điểm cao nhất 87; giai đoạn chưa làm tính 0; lượt học không đổi. Sửa 2 test cũ ghi luật cũ (lỗi Critical vẫn 95 / 80 điểm). Format sạch.
**Thay đổi hợp đồng API**: contract.43 (chỉ đổi ý nghĩa điểm).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-08 · BE-OUT-OF-BOUNDS · Lỗi ra ngoài khu vực hoạt động (contract.42)

**Đã làm** (nhánh `feature/BE-OUT-OF-BOUNDS-ranh-gioi`; Thái An 08/12, Unity FEAT-ranh-gioi-khu-vuc-hoat-dong cs:713): score_rules `OUT_OF_BOUNDS` (Rule 20: 100, min = max = 100, chí mạng) + migration `ScoreRuleOutOfBounds` (chỉ thêm một dòng); `ReferenceData.OutOfBoundsRule`; `RuleTemplates` có mẫu; openapi enum `MistakeType` thêm `OUT_OF_BOUNDS`. Không gắn vào giai đoạn: Unity ghi ở mọi bài lái, Backend chấm theo mặc định score_rules → giai đoạn 0 điểm, phiên FAILED.
**Kiểm tra**: test 399/399 (mới `Ra_ngoai_khu_vuc_hoat_dong_khong_gan_vao_giai_doan…` — hỏng khi chưa có quy tắc: phiên bị từ chối; qua khi có); `ScoringRules.Count` 16 → 17.
**Thay đổi hợp đồng API**: contract.42 (thêm giá trị enum). Web cần nhãn "Ra ngoài khu vực hoạt động" ở `simulation-settings/types` và sinh lại `api.ts`.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-07 · BE-SESSION-TIME · Thời gian từng giai đoạn và giây đã làm của phiên đang tập (contract.41)

**Đã làm** (nhánh `feature/BE-SESSION-TIME-thoi-gian-giai-doan`; Duy 07/12: dữ liệu thời gian đẩy lên Web hết, khớp với BE): `session_stages.started_at_sec`, `duration_sec` (Unity gửi trong `SessionStageRecord`, lưu khi nộp phiên), `training_sessions.elapsed_sec` (lưu từ `elapsedSec` của heartbeat) — migration `SessionStageTiming`, lệch ERD có chủ ý. Trả về: `SessionDetail.timeLimitMin`, `stages[].startedAtSec / durationSec / estimatedMinutes` (thời gian ước tính của kịch bản), `InProgressSession.elapsedSec`. Validator: thời gian không âm.
**Kiểm tra**: build 0 warning; test 398/398 (mới: lưu thời gian từng giai đoạn; heartbeat lưu giây đã làm); format sạch. Postgres dev: migration chạy; học viên start → heartbeat 412,5 s → `/sessions/in-progress` có `elapsedSec` 412,5; nộp 2 giai đoạn → chi tiết có `startedAtSec`, `durationSec`, `estimatedMinutes` 6, `timeLimitMin` 20; `durationSec` âm → 400 `stages[0].durationSec`.
**Thay đổi hợp đồng API**: contract.41 (chỉ thêm field; Unity cũ không gửi thì null).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-07 · BE-T09 · T-09 tách nhánh NỐI / THÁO như G-09

**Đã làm** (nhánh `feat/BE-T09-noi-thao-tach-nhanh`; Duy 07/12: "T-09 đang để Nối dính liền với Tháo, không giống F16D"; Unity nhánh `/main/develop/FIX-gop-y-0712-tractor`): `scenario_states.json` xuất lại từ Unity, sinh lại state variants — S09-F4D thành 2 nhánh: NỐI (đầu `F4D_EAST_COUPLE` móc trống → cuối `F4D_EAST_COUPLE_B` đã nối dolly ULD) và THÁO (đầu / cuối `F4D_EAST_COUPLE_B`, cuối móc trống). Bước giữ nguyên 12 bước (gộp hai nhánh như S09-F16D). Kèm đồng bộ điểm chờ băng chuyền `F4D_STAND20_BELT_WAIT` x 303,5 → 303,76 của S06 / S15-F4D (Unity đổi 30/11, chưa xuất). Migration `ScenarioS09F4DNoiThaoTachNhanh` (UpdateData `state_variants`). Test `T09_NOI_roi_THAO_khop_lien_mach_o_diem_B`.
**Kiểm tra**: build 0 warning; test 397/397; format sạch; Postgres dev: migration chạy, S09-F4D có 2 nhánh.
**Thay đổi hợp đồng API**: không (thêm nhánh trong dữ liệu `stateVariants`).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-07 · BE-TIME · Thời gian ước tính mỗi kịch bản, lỗi quá giờ giai đoạn, bỏ số chú thích (contract.40)

**Đã làm** (nhánh `feat/BE-thoi-gian-uoc-tinh`; Duy 07/12: thêm thời gian ước tính mỗi kịch bản, giai đoạn quá giờ trừ 10 lỗi Nặng, quá giờ cả bài thì dừng; tổng thời gian bài không nhỏ hơn tổng ước tính; xoá số (16) (19)…)
- `scenarios.estimated_minutes` (smallint, mặc định 5, lệch ERD có chủ ý), seed theo `ReferenceData.ScenarioMinutes` (31 kịch bản, 4 – 12 phút). Cách ra số: lượt làm thật trên máy dev (người thạo: Tractor-03 117 s, Tractor-06 189 s, Tractor-09 177 s, Pushback-04 64 s, Pushback-07 ~3 phút) và lái mẫu PlayMode (Pushback-03 194 s, Pushback-05 426 s, Pushback-08 95 s, Tractor-10 159 s) × ~2 cho học viên lần đầu, +1 phút nếu kịch bản có sự cố. Số chỉ là ước tính, cần chơi thật để chỉnh.
- score_rules `STAGE_OVERTIME` (10, 5 – 30): luôn được gắn vào giai đoạn (`AllowedRuleKeys`); không gắn thì Backend lấy mặc định 10 (Nặng). `RuleTemplates`.
- `ExerciseService`: `timeLimitMin` < tổng thời gian ước tính các giai đoạn → 422 `OUT_OF_RANGE` `timeLimitMin`. EX02-F16D 40 → 45 phút (tổng 41); đồng bộ bài định sẵn so cả `timeLimitMin`.
- `ScenarioSummaryDto` / `ScenarioDto.EstimatedMinutes` (vào `/client/content` nên Unity đọc được).
- Bỏ số chú thích giáo trình: 5 bước (S01-F4D bước 7, S02-F16D bước 4 – 5, S04-F16D bước 7 – 8) theo chữ Unity; `ReferenceData.VehicleComponents.cs` sinh lại từ danh mục Unity (46 chữ đổi); migration sửa CSDL đang chạy bằng SQL chỉ khi chữ còn đúng bản seed cũ (giữ chữ Training Manager sửa).
- Migration `ScenarioEstimatedMinutes`.
**Kiểm tra**: build Release 0 warning; test 396/396 (3 mới: tổng giờ < tổng ước tính bị chặn, mọi kịch bản có thời gian ước tính, chữ bước / bộ phận không còn số chú thích); format sạch; redocly lint không thêm lỗi. Postgres dev: migration chạy, 0 bộ phận còn số, `STAGE_OVERTIME` có; khởi động: 1 bài định sẵn lên phiên bản mới (EX02-F16D); `GET /scenarios` có `estimatedMinutes`; tạo bài EX04-F16D 10 phút → 422 "(13 phút)", 13 phút → 201 (đã xoá).
**Thay đổi hợp đồng API**: contract.40.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-12-07 · DOC · Bản sao SRS v7.0 khớp 31 kịch bản

**Đã làm** (nhánh `fix/DOC-srs-31-kich-ban`; Duy 07/12: bản sao SRS trong repo còn ghi 19 kịch bản trong khi code và bản docx đã là 31): xuất lại `docs/reports/Report03_SRS_v7.0.pdf` từ `AGVS_Material/Report/Report_Main/Report03_SRS/Report03_SRS_AGVS_v7.0.docx` (bản sửa 06/12) bằng ONLYOFFICE `x2t` (132 trang), `text/Report03_SRS_v7.0.txt` bằng `pdftotext -layout`. SRS nay ghi 31 kịch bản (19 chính thức + 12 kịch bản nối, Table 26), khớp `ReferenceData.cs`.
**Kiểm tra**: chỉ tài liệu; mở PDF xem trang bìa và Table 26 (S14 – S18-F4D) hiển thị đúng.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-06 · QA-0612 · Quyền bài tập theo người tạo, Training Manager cũng chờ duyệt (contract.39)

**Đã làm** (nhánh `fix/QA-0612-quyen-bai-tap`; Duy 06/12): chỉ người tạo sửa / nộp / đăng / rút / ngừng dùng bài (Training Manager không sửa bài người khác; bài của giảng viên không đăng thư viện). Training Manager nộp cũng PENDING, không tự duyệt bài mình — hàng chờ `/exercise-reviews`, đếm W-02, danh sách Bài chờ duyệt của Unity bỏ bài của chính mình. Xem: Training Manager thấy mọi bài trừ bản nháp của người khác; giảng viên thấy bài của mình + bài PUBLISHED (danh sách, demo Unity, giao lớp). `ExerciseVersion.authorName` (họ tên người soạn). Seed: bài định sẵn duyệt qua `ApproveSeedAsync` (không có endpoint); dữ liệu demo do Tuấn duyệt bài của Training Manager.
**Kiểm tra**: `dotnet test` 393/393.
**Ảnh hưởng Agent-Rules**: 03; openapi contract.39.

### 2026-12-06 · DOC · Nhánh mặc định GitHub là main

**Đã làm** (Duy 06/12): nhánh mặc định của repo trên GitHub đổi từ `develop` sang `main` (bản demo). 02 §4: PR task vẫn base `develop` — GitHub chọn sẵn `main` nên phải đổi base (`gh pr create --base develop`); 02 §6: nhánh mặc định là `main`. Đã xoá trên GitHub các nhánh task đã merge.
**Ảnh hưởng Agent-Rules**: 02, 03.

### 2026-12-06 · DEPLOY · VPS chạy `main`, tự cập nhật khi merge vào main

**Đã làm** (nhánh `chore/DEPLOY-tu-cap-nhat-main`; Duy 06/12: đẩy develop lên main, VPS nhận main và tự cập nhật khi có merge): `deploy/auto-update.sh` — cron 3 phút hỏi GitHub, `main` của Backend / Web có commit mới thì `backup.sh` → reset về `origin/main` → `docker compose up -d --build` / `build-web.sh main`; khoá `flock` chống chạy chồng; so với commit đã chạy thành công (`backups/.deployed-*`) nên build lỗi thì lần sau thử lại; cả thân script trong `main()` để `git reset` thay file giữa chừng không làm hỏng. README §1, §4, §9: clone / build theo `main`, cách cài cron.
**Kiểm tra**: `bash -n` sạch. **Chưa chạy** trên VPS.
**Ảnh hưởng Agent-Rules**: 03 (cách triển khai ở `deploy/README.md`).

### 2026-12-06 · QA-0612 · `/client/exercises` trả họ tên người soạn bài

**Đã làm** (nhánh `fix/QA-0612-ten-nguoi-soan-cho-unity`; Duy 06/12: Bài chờ duyệt trong Unity nên hiện tên giảng viên tạo bài): `ClientExerciseDto.OwnerName` = họ tên chủ bài (`Exercise.Owner`, đã nạp sẵn trong `ListForClientAsync`), có ở mọi danh sách; openapi contract.38 (`ClientExercise.ownerName`).
**Kiểm tra**: `dotnet test` 390/390 (test bài chờ duyệt kiểm thêm `OwnerName` của hai giảng viên).
**Thay đổi hợp đồng API**: contract.38, thêm field không bắt buộc — client cũ không ảnh hưởng.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-06 · QA-0612 · Chỉ người tạo lớp sửa lớp; Training Manager vẫn xem mọi lớp

**Đã làm** (nhánh `fix/QA-0612-lop-chi-chu-lop-sua`; Duy 06/12: Manager vẫn sửa được lớp của người khác): `ClassSupport.EnsureCanView` (TM hoặc người tạo) cho Get, ListMembers, danh sách bài giao; `EnsureOwner` (chỉ người tạo, 403 "Bạn chỉ sửa được lớp do mình tạo") cho Update, Archive, RegenerateCode, AddMembers, RemoveMember. `TrainingClassDto` thêm `InstructorName`; openapi contract.37 (`TrainingClass.instructorName` bắt buộc).
**Kiểm tra**: `dotnet test` 390/390 (test BR-12 mới: TM xem được, bị 403 khi sửa / thêm / xoá học viên / tạo mã / kết thúc lớp người khác, sửa được lớp của mình).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-03 · QA-0312 · Chỉ người tạo lớp mới giao bài (kể cả Training Manager)

**Đã làm** (nhánh `claude/project-thread-aq4mlv`; Hoàng 03/12: manager giao bài được cho mọi lớp, kể cả lớp không phải mình tạo): `ClassSupport.EnsureCanAssign` — giao bài, đổi hạn & tuỳ chọn, huỷ giao chỉ ở lớp có `InstructorId` = người gọi; lớp người khác → 403 `FORBIDDEN` "Bạn chỉ giao bài được cho lớp do mình tạo". Training Manager vẫn xem mọi lớp, bài đã giao, học viên, kết quả (BR-12 giữ nguyên phần xem / quản lý lớp).
**Kiểm tra**: build 0 warning; test 388/388 (thêm `Training_Manager_xem_duoc_bai_giao_moi_lop_nhung_chi_giao_doi_han_huy_o_lop_minh_tao`, sửa test BR-12 cũ). Postgres Docker + dữ liệu demo: `AGVS.CT-Duy` giao / đổi hạn / huỷ ở lớp K18-B của `AGVS.TM-Hoang` → 403; xem bài giao lớp đó 200; tự tạo lớp, thêm học viên, giao bài → 201; giảng viên đổi hạn ở lớp mình 200.
**Thay đổi hợp đồng API**: không thêm field; `POST /classes/{id}/assignments`, `PUT /assignments/{id}`, `POST /assignments/{id}/cancel` trả 403 khi người gọi không phải người tạo lớp.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-03 · QA-0312 · `GET /client/version` chỉ CLIENT_ACCESS

**Đã làm** (nhánh `fix/QA-0312-client-version-policy`; chạy NF-22 của Report 5 — 91 thao tác API × 4 vai trò): `/client/version` chỉ có `RequireAuthorization()` nên Admin cũng đọc được, lệch `x-permission: CLIENT_ACCESS` của hợp đồng / SRS Table 7. Đổi sang `Policies.Client`.
**Kiểm tra**: build 0 warning; API local: Admin → 403 `FORBIDDEN`, Trainee / Instructor (client launcher) → 200. Ma trận 364 cặp vai trò × thao tác còn lại khớp Table 7.
**Thay đổi hợp đồng API**: không (code theo đúng hợp đồng).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-03 · QA-0312 · Body thiếu danh sách trả 400 thay vì 500

**Đã làm** (nhánh `fix/QA-0312-null-list-500`; chạy lại test hệ thống Report 5 ngày 03/12 thấy `POST /exercises`, `PUT /exercises/{id}/draft` với body thiếu `stages` trả 500 `INTERNAL_ERROR`): rule danh sách chạy tiếp `.Must(s => s.Select(...))` sau khi `NotEmpty` / `NotNull` đã báo lỗi nên gặp null thì ném `ArgumentNullException`. Thêm `Cascade(CascadeMode.Stop)` cho 6 rule cùng kiểu: `Stages`, `Stages[i].RequiredStepOrders` (bài tập), `Steps`, `SpeedZones` (kịch bản), `Rules` (quy tắc chấm), `Limits` (giới hạn tốc độ).
**Kiểm tra**: build Release 0 warning; test 387/387 (5 mới `ValidatorNullListTests`, hỏng 5/5 khi bỏ phần sửa); `dotnet format` sạch. API local trước sửa: `{"name":"x"}` → 500.
**Thay đổi hợp đồng API**: không (trường hợp lỗi dữ liệu trả đúng 400 `VALIDATION_FAILED` như hợp đồng).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-12-03 · SR-29 · Đăng xuất Portal chặn access token ngay

**Đã làm** (nhánh `fix/SR-29-dang-xuat-portal`; lỗi SR-29 trong Project Tracking: đăng xuất Portal nhưng access token vẫn gọi được API thêm tối đa 15 phút): `ValidateAccessAsync` với client `portal` kiểm tra phiên (`sid`) còn ít nhất một refresh token chưa thu hồi, chưa hết hạn (`IRefreshTokenRepository.IsSessionActiveAsync`); không còn → 401 `AUTH_REQUIRED`. Xoay vòng refresh vẫn giữ phiên (token mới cùng `session_id`); đăng xuất, đổi mật khẩu, phát hiện refresh dùng lại, quá 8 giờ đều làm access token của phiên hết dùng ngay. Phiên Portal khác (trình duyệt khác) không bị ảnh hưởng. Launcher / Unity giữ kiểm tra `launcher_session_id` như cũ.
**Quyết định**: chỉ áp cho Portal (Launcher đăng xuất đã xoá `launcher_session_id`). Thêm một truy vấn mỗi request Portal; số refresh token của một người ít nên không thêm index (đã có `(user_id, client)`), không đổi schema.
**Kiểm tra**: build Release 0 warning; test 382/382 (2 mới: đăng xuất chặn ngay mà phiên khác vẫn dùng được, quá 8 giờ bị chặn; sửa test cũ dùng nhầm `sid` Launcher cho Portal); `dotnet format` sạch. Chưa gọi thử với Postgres thật (Docker máy làm task không chạy).
**Thay đổi hợp đồng API**: không (thêm trường hợp 401 `AUTH_REQUIRED` đã có trong hợp đồng; Web vốn làm mới token rồi về trang đăng nhập).
**Ảnh hưởng Agent-Rules**: 01 §7; 03.

### 2026-12-01 · FIX-thu-tu-ma-bai · Sắp danh sách bài theo mã như Unity

**Đã làm** (nhánh `feature/FIX-thu-tu-ma-bai`; Duy 01/12: Unity S-09 xếp theo số kịch bản, đồng bộ Web, cả mã bài): `GET /exercises?sort=code` trước so chuỗi thường nên S01-F16D xen S01-F4D, F16D đứng trước. `Exercises/ExerciseCodeOrder`: bài học `S0n-…` trước, rồi bài định sẵn `EXnn-…`, rồi bài tự soạn `EX-nnnn`; trong nhóm F4D trước F16D, theo số. `-code` đảo ngược đúng thứ tự đó.
**Kiểm tra**: build 0 lỗi; test 380/380 (thêm `ExerciseCodeOrderTests`); `dotnet format` sạch.
**Thay đổi hợp đồng API**: không (chỉ thứ tự của `sort=code`).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-30 · GĐ7 · T-02 khởi động F4D chuyển ra ô 3 GSE-A

**Đã làm** (nhánh `feat/t02-o3-gse-a` từ develop; Unity 29/11 làm lại bài học T-02: từ cabin nhà xưởng ra ô 3 dãy GSE-A, cùng chỗ T-01 / T-11 / T-03; mã kịch bản và 8 mã bước giữ nguyên): `scenario_states.json` xuất lại, sinh lại state variants S02-F4D — đầu `F4D_GSEA_BAY3` cabin, máy tắt, số D, phanh tay nhả (trước `F4D_WORKSHOP`, N, phanh tay); cuối `F4D_GSEA_BAY3` cabin, máy nổ, N, phanh tay (= đầu S03-F4D). 62 cặp ghép được (thêm S02 → S03-F4D, S12-F4D dolly rỗng / có ULD, S15-F4D, S17-F4D). Migration `ScenarioT02O3GseA` (UpdateData `state_variants` 1 kịch bản). `StageContinuityTests`: S01 → S02 nay cùng ô (lệch người học, chèn, phanh tay, số); thêm S02 → S03 khớp hẳn.
**Kiểm tra**: `dotnet format` sạch; test 379/379.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-28 · GĐ6 · State variants theo Unity: hướng xe cuối PB-01, số bước G-05, chỗ cạnh xe nâng ULD

**Đã làm** (nhánh `feat/gd6-pb01-huong-xe` từ develop; Unity develop cs:573 (An cs:568 – 570) + nhánh `/main/develop/GD6-PB01-huong-xe` cs:574): `scenario_states.json` xuất lại, sinh lại state variants.
- `F16D_PB01_VISIBLE` hướng 90° (xe quay mặt về tàu bay) ở cuối S09-F16D THÁO và đầu S05-F16D VỀ — trước ghi 270°.
- S05-F16D số bước ĐI 8, VỀ 7, Từ TW-01 7 (trước 5).
- `F4D_STAND20_ULD_LOADER` (cuối S05-F4D, đầu S13-F4D) đo bằng tâm sàn dolly.
- Migration `ScenarioPb01HuongXe` (UpdateData `state_variants` 4 kịch bản).
**Kiểm tra**: `dotnet format` sạch; test 378/378.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-28 · GĐ6 · 10 bài luyện tập định sẵn liền mạch mọi cặp giai đoạn

**Đã làm** (nhánh `feat/gd6-sua-bai-dinh-san` tách từ #189 — merge sau #189; plan bài tập liền mạch mục 4b): 5 bài chèn kịch bản nối.
- EX01-F4D: S01 → **S11** → S03 → S04 (T-02 khởi động trong nhà xưởng không nối được bãi).
- EX02-F4D: **S12** (có ULD) → S10 ĐI → S05 TIẾN → **S13** (có ULD) → S10 VỀ → **S14** (sự cố OBSTACLE chuyển từ S08 cũ sang S14), giới hạn 45 phút.
- EX05-F4D: S01 → **S11** → **S12** (có ULD) → S10 ĐI (WARNING_LIGHT) → S05 LÙI.
- EX02-F16D: S01 → S02 → **S10** → S05 ĐI → **S11** → S06 TIẾN (sương nhẹ từ S05, TOWBAR_DISCONNECTED ở S06 — gắn theo giai đoạn nên tự dời).
- EX03-F16D: … → S05 VỀ → **S12** → S04.
- Sửa `SyncRulesAsync`: so cả kịch bản và sự cố của từng stage — trước chỉ so quy tắc + nhánh nên EX01-F4D (S02 → S11 cùng bộ quy tắc) không lên phiên bản mới.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 378/378 (`Ca_10_bai_dinh_san_lien_mach_moi_cap_giai_doan`, chuỗi 5 bài theo plan). Postgres dev (không reset): khởi động lần 1 tạo 8 bài học mới + 4 bài lên phiên bản mới, sau khi sửa so sánh lần 2 thêm EX01-F4D (không bài nào lên phiên bản thừa); `GET /exercise-versions/{id}`: 8 bài nhiều giai đoạn `continuity` khớp mọi cặp, 2 bài một giai đoạn.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · S05-F16D nhánh "Từ TW-01" (sau G-13, về cổng bãi GSE-1)

**Đã làm** (nhánh `feat/gd5-g05-tu-tw01` tách từ #188 — merge sau #188; Unity nhánh `/main/develop/GD5-G05-ve-tu-tw01` cs:566): `scenario_states.json` xuất lại, state variants S05-F16D thêm nhánh `Từ TW-01`: đầu `F16D_TW01_VISIBLE` cần ở móc sau (= cuối S13-F16D), cuối `F16D_GSE1_GATE_IN` (= đầu S12-F16D). Bước, quy tắc giữ như nhánh VỀ (cùng lớp bài học Unity). Migration `ScenarioS05F16DTuTW01` (UpdateData `state_variants`). `StageContinuityTests`: S08 → S13 → S05 (trống nhánh) → S12 khớp cả 3 cặp, S05 tự chọn `Từ TW-01`.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 373/373; 49 cặp ghép được (thêm S13 → S05 Từ TW-01, S05 Từ TW-01 → S12).
**Thay đổi hợp đồng API**: không (thêm một nhánh trong dữ liệu `stateVariants`).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #27 S13-F16D-ThaoCanSauKeoTien (G-13)

**Đã làm** (nhánh `feat/gd5-g13-thao-can-sau-keo-tien` tách từ nhánh T-14 và merge nhánh G-06 LÙI stand 30 — merge sau #185 và #187; Unity nhánh `/main/develop/GD5-G13-thao-can-sau-keo-tien` cs:565)
- Kịch bản #27 `S13-F16D-ThaoCanSauKeoTien` "Tháo cần sau kéo tiến" (F16D, M-096 8.4.1, 8.5.3, nhóm TowbarConnection, sự cố OBSTACLE): mục tiêu COMPLETE_STEPS (TW-01, ≤ 4 m, ≤ 5 km/h), 8 bước theo Unity (`t01-permit` … `t08-handover`, như S09-F16D THÁO; bước 2 bơm hạ bánh cần, tháo khỏi móc sau; bước 3 tiến xe ra điểm tổ bay nhìn thấy), quy tắc như S09-F16D.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: đầu `F16D_TW01_END` đã nối móc sau (= cuối S08-F16D), cuối `F16D_TW01_VISIBLE` cần ở móc sau.
- Migration `ScenarioS13F16DThaoCanSauKeoTien` (chỉ InsertData). Bài LEARN thứ 27 tự tạo.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 27 kịch bản, 13 F16D); 47 cặp ghép được (thêm S08-F16D → S13-F16D).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #26 S14-F4D-TraDollyVeBai (T-14)

**Đã làm** (nhánh `feat/gd5-t14-tra-dolly-ve-bai` tách từ nhánh T-13 — merge sau #183, #184; Unity nhánh `/main/develop/GD5-T14-tra-dolly-ve-bai` cs:561)
- Kịch bản #26 `S14-F4D-TraDollyVeBai` "Trả dolly về bãi, tới điểm đỗ" (F4D, M-095 3.2, 5.1, 5.2.4, nhóm TrailerTransport, sự cố OBSTACLE, BRAKE_FAILURE): mục tiêu COMPLETE_STEPS (đích PARKING-AREA ≤ 2 m, ≤ 5 km/h), 6 bước theo Unity (`tow`, `secure`, `dolly-secure`, `unhitch`, `pull-away`, `finish`), quy tắc như S12-F4D.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: đầu `F4D_GSE_MARSHAL_IN` dolly rỗng (= cuối S10-F4D VỀ), cuối `F4D_GSEA_ROW_20M` móc trống (= đầu S04-F4D).
- Migration `ScenarioS14F4DTraDollyVeBai` (chỉ InsertData). Bài LEARN thứ 26 tự tạo.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 26 kịch bản, 14 F4D); 46 cặp ghép được (thêm S10-F4D VỀ → S14, S14 → S04-F4D); chuỗi F4D của plan T-01 → T-11 → T-12 → T-10 ĐI → T-05 → T-13 → T-10 VỀ → T-14 → T-04 khớp mọi cặp.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #25 S13-F4D-RoiXeNangVeDiemCho (T-13)

**Đã làm** (nhánh `feat/gd5-t13-roi-xe-nang-ve-diem-cho` tách từ nhánh T-12 — merge sau #183; Unity nhánh `/main/develop/GD5-T13-roi-xe-nang-ve-diem-cho` cs:560)
- Kịch bản #25 `S13-F4D-RoiXeNangVeDiemCho` "Rời xe nâng ULD về điểm chờ" (F4D, M-095 5.1, 5.2.2, nhóm TrailerTransport, sự cố OBSTACLE, BRAKE_FAILURE): mục tiêu REACH_ZONE (từ ULD-LOADER-A320 tới RED-LINE ≤ 2 m, ≤ 5 km/h), 5 bước theo Unity (`unload`, `wait`, `back-out`, `leave`, `park`; nhánh dolly rỗng không có `unload`), quy tắc như S05-F4D.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: đầu `F4D_STAND20_ULD_LOADER` (= cuối S05-F4D, 4 nhánh), cuối `F4D_STAND20_ERA_WAIT_OUT` dolly rỗng (= đầu S10-F4D VỀ).
- Migration `ScenarioS13F4DRoiXeNangVeDiemCho` (chỉ InsertData). Bài LEARN thứ 25 tự tạo.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 25 kịch bản, 13 F4D); 44 cặp ghép được (thêm S05-F4D ×4 → S13, S13 ×2 → S10-F4D VỀ).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #24 S12-F4D-NoiDollyRaTapKet (T-12)

**Đã làm** (nhánh `feat/gd5-t12-noi-dolly-ra-tap-ket`; Duy 28/11: tiếp plan bài tập liền mạch GĐ5, chuỗi F4D — Unity nhánh `/main/develop/GD5-T12-noi-dolly-ra-tap-ket` cs:559)
- Kịch bản #24 `S12-F4D-NoiDollyRaTapKet` "Nối dolly, kéo ra điểm tập kết" (F4D, M-095 3.2, 5.1, 5.2.2, nhóm TrailerTransport, sự cố OBSTACLE): mục tiêu HITCH_DOLLY (đích PARKING-AREA ≤ 2 m, ≤ 5 km/h), 8 bước theo Unity (`reverse`, `approach`, `leave-cab`, `hitch`, `uld`, `dolly-brake-off`, `board`, `tow`; nhánh dolly rỗng không có `uld`), quy tắc bắt buộc COLLISION_CRITICAL / STEP_ORDER / STEP_MISSING / STOP_POSITION, tuỳ chọn COLLISION / PARKING_BRAKE / CHAIN_UNSTABLE.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: đầu `F4D_GSEA_BAY3` cabin, máy nổ, móc trống (= cuối S11-F4D), cuối `F4D_GSE_MARSHAL` đã nối dolly rỗng / có ULD (= đầu S10-F4D ĐI cùng nhánh).
- Migration `ScenarioS12F4DNoiDollyRaTapKet` (chỉ InsertData). Bài LEARN thứ 24 do `ContentSeedService` tự tạo.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 24 kịch bản, 12 F4D); 38 cặp ghép được (thêm S11-F4D → S12 ×2, S12 → S10-F4D ĐI ×2).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #23 S11-F4D-KhoiDongTaiBai (T-11)

**Đã làm** (nhánh `feat/gd5-t11-khoi-dong-tai-bai`; Duy 28/11: tiếp plan bài tập liền mạch GĐ5, chuỗi F4D — Unity nhánh `/main/develop/GD5-T11-khoi-dong-tai-bai`)
- Kịch bản #23 `S11-F4D-KhoiDongTaiBai` "Thu chèn, lên xe, khởi động tại bãi" (F4D, M-095 3.1, 5.2.2, nhóm BasicDriving, sự cố WARNING_LIGHT): mục tiêu COMPLETE_STEPS, 6 bước theo Unity (`chock-off`, `board`, `main-switch`, `key-on`, `start`, `check`), quy tắc bắt buộc COLLISION_CRITICAL / STEP_ORDER / STEP_MISSING, tuỳ chọn PARKING_BRAKE.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: T-11 đầu `F4D_GSEA_BAY3` dưới đất, máy tắt, chèn bánh (= cuối S01-F4D, S04-F4D), cuối `F4D_GSEA_BAY3` cabin, máy nổ (= đầu S03-F4D).
- Migration `ScenarioS11F4DKhoiDongTaiBai`. Bài LEARN thứ 23 do `ContentSeedService` tự tạo.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 23 kịch bản, 11 F4D); 34 cặp ghép được (thêm S01-F4D ×2 → S11, S04-F4D → S11, S11 → S03-F4D).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #22 S12-F16D-CatCanVeBai (G-12)

**Đã làm** (nhánh `feat/gd5-g12-cat-can-ve-bai`; Duy 28/11: tiếp plan bài tập liền mạch GĐ5 — Unity nhánh `/main/develop/GD5-G12-cat-can-ve-bai`)
- Kịch bản #22 `S12-F16D-CatCanVeBai` "Cất cần kéo, chạy về điểm đỗ" (F16D, M-096 8.4.1, 8.1.2, nhóm TowbarConnection, sự cố BRAKE_FAILURE / OBSTACLE): mục tiêu REACH_ZONE (dung sai 3 m, 25 km/h), 5 bước theo Unity (`k01-hold` … `k05-finish`), quy tắc bắt buộc COLLISION_CRITICAL / STEP_ORDER / STOP_POSITION, tuỳ chọn COLLISION / OVERSPEED / PARKING_BRAKE; trích sổ tay 2 đoạn.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: G-12 đầu `F16D_GSE1_GATE_IN` cần móc sau (= cuối S05 VỀ), cuối `F16D_GSE1_LANE_FINISH` móc trống (= đầu S04).
- Migration `ScenarioS12CatCanVeBai`. Bài LEARN thứ 22 do `ContentSeedService` tự tạo.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 22 kịch bản, 12 F16D); 30 cặp ghép được (thêm S05 VỀ → S12, S12 → S04).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #21 S11-F16D-ChuyenCanMocTruoc (G-11)

**Đã làm** (nhánh `feat/gd5-g11-chuyen-can-moc-truoc`; Duy 28/11: tiếp plan bài tập liền mạch GĐ5 — Unity nhánh `/main/develop/GD5-G11-chuyen-can-moc-truoc`)
- Kịch bản #21 `S11-F16D-ChuyenCanMocTruoc` "Chuyển cần kéo sang móc trước" (F16D, M-096 8.4.2, 8.3.2, nhóm TowbarConnection, sự cố OBSTACLE): mục tiêu HITCH_TOWBAR (TOWBAR-APPROACH, từ WAITING-POINT), 7 bước theo Unity (`m01-hold` … `m07-ready` — có bước bơm nâng vòng kéo ngang chốt của plan mục 5c), quy tắc bắt buộc COLLISION_CRITICAL / STEP_ORDER, tuỳ chọn COLLISION / PARKING_BRAKE; trích sổ tay 2 đoạn.
- `scenario_states.json` xuất lại từ Unity, sinh lại state variants: G-11 đầu / cuối `F16D_STAND20_WAIT75`, cần móc sau → móc trước → 28 cặp ghép được (thêm S05 ĐI → S11, S11 → S06 TIẾN).
- Migration `ScenarioS11ChuyenCanMocTruoc` (thêm scenario, objective, 7 step). Bài LEARN thứ 21 do `ContentSeedService` tự tạo lúc khởi động.
**Kiểm tra**: build 0 lỗi; `dotnet format` sạch; test 372/372 (đếm 21 kịch bản, 11 F16D).
**Thay đổi hợp đồng API**: không (chỉ thêm dữ liệu).
**Ảnh hưởng Agent-Rules**: 01 §8 (kịch bản nối); 03.

### 2026-11-28 · GĐ5 · Kịch bản nối #20 S10-F16D-LapCanTaiBai (G-10)

**Đã làm** (nhánh `feat/gd5-g10-lap-can-tai-bai`; Duy 28/11: plan bài tập liền mạch, giai đoạn 5 — Unity cs:551 nhánh `/main/develop/GD5-G10-lap-can-tai-bai`)
- Kịch bản #20 `S10-F16D-LapCanTaiBai` "Lắp cần kéo tại bãi, chạy ra cổng" (F16D, M-096 8.4.2, 8.2.2, nhóm TowbarConnection, sự cố BRAKE_FAILURE / OBSTACLE): mục tiêu REACH_ZONE (dung sai 3 m, 25 km/h), 8 bước theo Unity (`l01-check` … `l06-ready`, `y07-depart`, `y08-gate`), quy tắc bắt buộc COLLISION_CRITICAL / STEP_ORDER / STEP_MISSING / STOP_POSITION / TOW_ANGLE, tuỳ chọn COLLISION / OVERSPEED / PARKING_BRAKE / LIGHTS; trích sổ tay 3 đoạn.
- `scenario_states.json` xuất lại từ Unity, sinh lại `ReferenceData.ScenarioStates.cs`: G-10 đầu `F16D_GSE1_SP02` (= cuối S02-F16D), cuối `F16D_GSE1_GATE` cần ở móc sau (= đầu S05-F16D ĐI) → 26 cặp ghép được (thêm S02 → S10, S10 → S05 ĐI).
- Migration `ScenarioS10LapCanTaiBai` (thêm scenario, objective, 8 step). Bài LEARN thứ 20 do `ContentSeedService` tự tạo lúc khởi động.
**Kiểm tra**: build 0 lỗi; test 372/372 (đếm 20 kịch bản, 10 F16D).
**Thay đổi hợp đồng API**: không (chỉ thêm dữ liệu).
**Ảnh hưởng Agent-Rules**: 01 §8 (kịch bản nối); 03.

### 2026-11-28 · GĐ4 · Lưu cách vào giai đoạn, bài định sẵn ghi rõ nhánh

**Đã làm** (nhánh `feature/GD4-entry-nhanh-dinh-san`, tách từ GĐ2 #176 — merge sau #176; Duy 28/11: phần Backend của giai đoạn 4)
- `session_stages.entry` (enum `StageEntry`: Continued / AutoTransition, migration `SessionStageEntry` — thêm cột cho phép trống): `SessionStageRecord.Entry` (Unity gửi), lưu khi nộp phiên, trả ở `SessionDetailStageDto.Entry`.
- 6 bài luyện tập định sẵn ghi rõ nhánh theo đúng ý cũ của Unity: EX02-F4D (S10 ĐI · có ULD, S05 TIẾN · có ULD, S10 VỀ, S08 ô thẳng), EX05-F4D (S10 ĐI · có ULD, S05 LÙI · có ULD — theo plan), EX02-F16D (S09 LẮP, S05 ĐI, S06 TIẾN), EX03-F16D (S06 TIẾN, S09 THÁO, S05 VỀ), EX04-F16D (S06 TIẾN), EX05-F16D (S06 LÙI). Đồng bộ lúc khởi động so cả nhánh → bài lên phiên bản mới (BR-20, phiên bản cũ giữ cho lượt đã làm). `ContentSeedService.PracticeChains` cho test.
**Kiểm tra**: build 0 warning; test 372/372 (mới: lưu entry từng giai đoạn; nhánh bài định sẵn hợp lệ; EX03-F16D liền mạch 3 cặp đầu, cặp S05 VỀ → S04 còn hở tới G-12); format sạch. Postgres dev (không reset): migration chạy, khởi động "6 bài định sẵn có phiên bản mới"; EX03-F16D v2 nhánh TIẾN | – | THÁO | VỀ | –, liền mạch khớp / khớp / khớp / lệch; học viên nộp phiên EX04-F16D 2 giai đoạn (entry null, CONTINUED) → 200 PASSED, chi tiết phiên trả đúng entry.
**Thay đổi hợp đồng API**: contract.36.
**Ảnh hưởng Agent-Rules**: 01 §8 (bài liền mạch); 03.

### 2026-11-28 · GĐ2 · Trạng thái đầu / cuối kịch bản, nhánh của giai đoạn, cảnh báo liền mạch

**Đã làm** (nhánh `feature/GD2-lien-mach-giai-doan`; Duy 28/11: plan bài tập nhiều giai đoạn liền mạch, giai đoạn 2 — sau GĐ1 Unity cs:545 / cs:547)
- `tools/scenario-states/gen.cjs`: đọc `scenario_states.json` (xuất từ Unity, AGVS ▸ Học quy trình ▸ Xuất trạng thái đầu - cuối kịch bản) → `ReferenceData.ScenarioStates.cs` (19 kịch bản, 28 nhánh; biến thể "Có hư hỏng" trùng trạng thái nên gộp, khác thì công cụ báo lỗi). Bảng nằm trong lớp lồng để không phụ thuộc thứ tự khởi tạo giữa file partial.
- Cột `scenarios.state_variants` (jsonb), `exercise_stages.branch` (varchar(48)) — migration `ScenarioStateVariants` (thêm cột + UpdateData, không xoá dữ liệu). Bước S03-F4D đổi theo T-03 làm lại ở Unity (lùi ra khỏi ô 3 → quay đầu → thử phanh → số L → quay đầu → về khung trắng trước ô 3; mã `curve-2` thay `to-reverse`, vẫn 9 bước, cùng Id). Đường chạy demo S03-F4D theo đường mới.
- `StageContinuity` (thuần): so từng cặp giai đoạn liền nhau (chỗ đỗ + khoảng cách / lệch hướng khi cùng vật đo, người học, máy / điện, phanh tay, số, móc, bánh đỡ cần, chèn), chọn nhánh cho cả chuỗi (nhánh giai đoạn giữa dùng chung cho hai cặp), gợi ý nhánh khi để trống; kịch bản chưa có bảng thì bỏ qua cặp đó. `ExerciseVersionDto.Continuity`, `ExerciseValidationResultDto.Continuity`, `ExerciseStageDto.Branch` (lưu, nhân bản giữ), `ScenarioDto.StateVariants`.
**Quyết định**: chỉ cảnh báo, không chặn (plan đã chốt); cùng mã chỗ đỗ mới là cùng chỗ (luật Unity "Chỗ đỗ dùng chung"). Cảnh báo cho thấy 5 bài định sẵn cần sửa ở GĐ6 (vd. EX01-F4D S01 → S02: bãi ↔ nhà xưởng; S05-F16D ĐI → S06: cần ở móc sau ↔ móc trước).
**Kiểm tra**: build 0 warning; test 369/369 (9 `StageContinuityTests`, 3 test ExerciseService: nhánh sai / nhánh thừa 400, lưu nhánh + cảnh báo không chặn nộp, nhân bản giữ nhánh); format sạch; redocly lint không thêm lỗi so với develop. Postgres dev (CSDL đang có dữ liệu, không reset): migration chạy; `GET /scenarios/{S06-F16D}` có 2 nhánh; bước S03 mới; tạo bài S06 (LÙI) → S07: 201 + cảnh báo móc kéo; để trống nhánh: khớp, gợi ý TIẾN; nhánh "XOAY" → 400 `stages[0].branch`; không token 401; đã xoá bài thử. `/openapi/v1.json` có field mới.
**Thay đổi hợp đồng API**: contract.35.
**Ảnh hưởng Agent-Rules**: 01 §8 (bài liền mạch); 03.
**Gợi ý cho người làm tiếp**: thứ tự phát hành — merge PR này → cập nhật VPS (migration, không reset) → mới phát hành bản Unity GĐ1 (bước S03 mới). GĐ3 Web: hiện `continuity`, chọn `branch` theo `stateVariants`.

### 2026-11-28 · BE-ASSIGN · Giao bài có chọn số lần làm, cách lấy điểm, cho làm trễ

**Đã làm** (nhánh `feature/BE-ASSIGN-tuy-chon-giao-bai`, tách từ BE-TESTRUN #174; Duy 28/11: lúc giao bài cho lớp thêm số lần làm tối thiểu 1, lấy điểm cao nhất hay trung bình, thêm tính năng cần thiết)
- `class_exercises` thêm `max_attempts` (1 – 20, null = không giới hạn), `scoring_method` (Best / Latest / Average / First, mặc định Best), `allow_late` (mặc định true) — migration `AssignmentOptions`, lệch ERD có chủ ý.
- `AttemptStats.Of(attempts, assignment)` lấy điểm theo cách của bài giao: cao nhất (BR-27), lượt gần nhất, lượt đầu, trung bình các lượt có điểm (đạt khi trung bình ≥ ngưỡng đạt của bài). Mọi số liệu theo bài giao (W-11, W-12, `/client/exercises`, số học viên đạt) đi qua đây nên đổi theo.
- Giao bài / đổi bài giao nhận `maxAttempts`, `scoringMethod`, `allowLate` (PUT: maxAttempts null = bỏ giới hạn, hai cái kia null = giữ; hạn cũ đã qua mà không đổi thì vẫn lưu được tuỳ chọn khác). Số lần ngoài 1 – 20 → 400 `maxAttempts`.
- Bắt đầu phiên ASSIGNED: đủ số lượt → 422 `ATTEMPTS_EXHAUSTED`; quá hạn mà không cho làm trễ → 422 `ASSIGNMENT_OVERDUE`.
- `/client/exercises` bài giao có `maxAttempts`, `scoringMethod`, `allowLate`.
**Kiểm tra**: build 0 warning, test 357/357 (9 test mới: 6 cách lấy điểm, 2 chặn bắt đầu phiên, 1 giao / đổi tuỳ chọn).
**Thay đổi hợp đồng API**: contract.34 — schema `ScoringMethod`, `AssignExerciseRequest` / PUT `/assignments/{id}` / `Assignment` thêm 3 trường, `ClientExercise` thêm 3 trường, mã `ATTEMPTS_EXHAUSTED`, `ASSIGNMENT_OVERDUE`.
**Ảnh hưởng Agent-Rules**: 01 §8 (bài giao có tuỳ chọn); 03.

### 2026-11-28 · BE-TESTRUN · Bài nháp chưa đủ điều kiện thì Unity không cho chạy thử

**Đã làm** (nhánh `feature/BE-TESTRUN-du-dieu-kien`, tách từ BE-EXERCISE #173; Duy 28/11: bài nháp chưa đủ điều kiện vẫn lưu được nhưng Unity vẫn cho chạy thử — chọn đề xuất không thêm trạng thái mới): `ExerciseService.Completeness` (kiểm tra BR-23 của Nộp duyệt) dùng chung, `CompletenessMessages` đổi `stages[i].…` thành "Giai đoạn i+1: …". `/client/exercises` → mỗi bài ở `testRun` có `testRunIssues` (rỗng = chạy thử được). `ExerciseSummary.draftIssueCount` cho bản DRAFT / RETURNED (W-07 ghi Đang soạn / Sẵn sàng chạy thử); `ListWithVersionsAsync` nạp thêm quy tắc + score rule để đếm.
**Kiểm tra**: build 0 warning, test 348/348 (2 test mới).
**Thay đổi hợp đồng API**: contract.33 — `ClientExercise.testRunIssues`, `ExerciseSummary.draftIssueCount`.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-28 · BE-EXERCISE · Xoá bài nháp của chính mình

**Đã làm** (nhánh `feature/BE-EXERCISE-xoa-ban-nhap`; Duy 28/11: thêm nút xoá bài tập dạng nháp mà chính mình tạo): `DELETE /exercises/{id}` (`ExerciseService.DeleteAsync`) — chỉ tác giả (Training Manager cũng không xoá bài người khác), bài không định sẵn, mọi phiên bản DRAFT hoặc RETURNED (chưa từng duyệt nên chưa giao lớp, chưa có kết quả học viên); còn lại 403 `FORBIDDEN` / 422 `INVALID_STATE` (bài đã nộp / duyệt dùng Ngừng dùng). Lượt chạy thử (TEST_RUN) trên các phiên bản xoá theo (`IExerciseRepository.RemoveAsync`: phiên + enrollment bằng ExecuteDelete, telemetry / giai đoạn / vi phạm theo FK cascade; bài, phiên bản, stage, quy tắc theo cascade khi SaveChanges). Audit `EXERCISE_DELETED`.
**Kiểm tra**: build 0 warning, test 346/346 (4 test mới: xoá kèm lượt chạy thử, xoá bài bị trả lại, không xoá bài người khác kể cả Training Manager, không xoá bài chờ duyệt / đã duyệt).
**Thay đổi hợp đồng API**: contract.32 — `DELETE /exercises/{exerciseId}`, audit action `EXERCISE_DELETED`.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-28 · BE-CLIENT · Gói nội dung cho Unity có thiết bị kéo đẩy và bộ phận ngừng dùng; khoá trường gắn mô hình

**Đã làm** (nhánh `feature/BE-CLIENT-xe-cho-unity`; Duy 28/11: thông tin xe / bộ phận sửa trên Portal thì Unity đổi theo; xác định trường nào đổi được): `ClientContentService` — gói có `equipment` (TOWBAR_AERO, TOWBAR_HYDRO, DOLLY_5FT, cùng dạng `VehicleDetailDto`, nằm trong hash `contentVersion`); bộ phận RETIRED không còn bị bỏ mà gửi kèm `status` để Unity ẩn (Unity cần biết bộ phận nào bị ngừng dùng; bộ phận vắng mặt có thể chỉ là Unity có mà CSDL chưa có). `CatalogService.UpdateComponentAsync` chỉ đổi phần chữ (`ApplyText`): mã, khu vực, highlight key (Unity khớp bộ phận theo khoá này = Id trong danh mục), thứ tự giữ nguyên, giá trị gửi lên bị bỏ qua. Thêm bộ phận (`CreateComponentAsync`, Web không dùng) giữ nguyên.
**Kiểm tra**: build 0 warning, test 342/342 (đổi `Goi_co_ca_bo_phan_ngung_dung_kem_trang_thai_de_Unity_an`; ES01 kiểm `equipment`; VS03 kiểm sửa bộ phận không đổi 4 trường).
**Thay đổi hợp đồng API**: contract.31.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-28 · BE-EXERCISES · Giảng viên chỉ thấy bài mình + bài đã đăng; bài định sẵn thuộc CTDuy

**Đã làm** (nhánh `fix/BE-EXERCISES-giang-vien-bai-da-dang`; Duy 28/11: W-07 phải biết ai soạn; Manager thấy hết, giảng viên thấy bài của mình và bài Manager đã đăng; bài có sẵn ghi Manager CTDuy soạn): `ExerciseService` — giảng viên thấy bài người khác chỉ khi có phiên bản PUBLISHED (trước: READY hoặc PUBLISHED), danh sách hiện đúng phiên bản đã đăng, xem phiên bản chưa đăng của người khác → 403. `ExerciseSummary.ownerName`. `ContentSeedService`: chủ bài định sẵn là `DemoTeam.Manager` (AGVS.CT-Duy) khi tài khoản đó có và là Training Manager còn dùng — bài đang thuộc `agvs-system` được chuyển sang lúc khởi động; không có thì giữ tài khoản hệ thống.
**Kiểm tra**: build 0 warning, test 341/341 (đổi `Danh_sach_Instructor_thay_bai_cua_minh_va_bai_da_dang_cua_nguoi_khac`). Postgres dev: khởi động "chuyển 29 bài định sẵn sang AGVS.CT-Duy"; AGVS.TM-Hoang thấy 32 bài = bài của mình (RETURNED, READY) + bài đã đăng.
**Thay đổi hợp đồng API**: contract.30.

### 2026-11-28 · BE-RESULTS (sửa 3) · Làm bài ở lớp nào chỉ tính cho lớp đó

**Đã làm** (nhánh `fix/BE-RESULTS-luot-theo-bai-giao`, tách từ `feature/BE-CLASS-bai-giao-nhan-xet` (#169); Duy 28/11: 3 lớp giao cùng một bài, học viên ở cả 3 lớp, làm ở 1 lớp thì 2 lớp kia cũng có kết quả): enrollment ASSIGNED duy nhất theo học viên × phiên bản nên tách theo mốc giao không đủ khi các lớp giao cùng lúc. Cột `training_sessions.class_exercise_id` (migration `SessionClassAssignment`, lệch ERD có chủ ý) = bài giao Unity gửi trong `assignmentId` lúc bắt đầu / nộp phiên; phiên cũ điền bài giao gần nhất trước lúc bắt đầu. Lượt của một bài giao (`AttemptStats.For`) = phiên gắn đúng bài giao, hoặc phiên chưa gắn (cũ) bắt đầu từ lúc giao. Dùng cho W-12 dòng bài giao (cả lỗi hay gặp, nhận xét mới nhất), W-11 "Đạt / học viên" (`CountPassedAsync(assignment, …)`), chi tiết phiên (lớp lấy từ bài giao của phiên, danh sách lượt chỉ của bài giao đó), quyền nhận xét (người giao chính bài giao của phiên). `/client/exercises` `assigned`: bỏ gộp theo phiên bản (QA-M4) — mỗi bài giao một dòng; Unity vốn phân biệt thẻ theo `assignmentId` nên không phải sửa.
**Kiểm tra**: build 0 warning; test 342/342 (thay `QA_M4_…thay_mot_dong` bằng `Hoc_vien_o_ba_lop_cung_duoc_giao_mot_bai_lam_o_lop_nao_chi_tinh_cho_lop_do`; phiên nộp gắn đúng bài giao). Postgres dev: migration gắn lớp cho 324/324 phiên bài giao cũ; API thật: 3 lớp giao EX PRACTICE, AGVS.HNT-An ở cả 3 → Unity 3 thẻ; nộp ở lớp A (100 PASSED) → thẻ A PASSED 1 lượt, B / C NOT_STARTED 0 lượt; W-11 A 1/1, B 0/1, C 0/1; W-12 tương ứng.
**Thay đổi hợp đồng API**: không đổi field; `/client/exercises` `assigned` một dòng / bài giao (đảo lại ghi chú contract.23).
**Ảnh hưởng Agent-Rules**: 01 §8 (Kết quả); 03.

### 2026-11-28 · BE-CLASS · Ai nhận xét, phiên bài giao thuộc lớp nào

**Đã làm** (nhánh `feature/BE-CLASS-bai-giao-nhan-xet`; Duy 28/11: W-11 bài đã giao xem được người giao, nhận xét, người nhận xét; W-13 không biết học viên làm bài của lớp nào): cột `training_sessions.commented_by_id`, `commented_at` (migration `SessionCommentAuthor`, lệch ERD có chủ ý — ERD chỉ có `instructor_comment`), `CommentAsync` ghi người viết + lúc viết (xoá nhận xét thì xoá luôn). Nhận xét đã có điền người viết = người giao bài (từ 27/11 chỉ người giao mới nhận xét được). `SessionDetail`: `className` / `assignedBy` của bài giao gần nhất trước lúc bắt đầu phiên (`IResultRepository.ListTraineeAssignmentsAsync`), `commentedBy`, `commentedAt`. Dòng bài giao W-12: nhận xét mới nhất trong các lượt từ lúc lớp giao (`latestComment`, `commentedBy`, `commentedAt`, `commentedSessionId`); `SessionAttempt` mang thêm nhận xét.
**Kiểm tra**: build 0 warning; test 342/342 (thêm `Nhan_xet_luu_nguoi_viet_chi_tiet_co_lop_va_nguoi_giao`).
**Thay đổi hợp đồng API**: contract.29 (chỉ thêm field).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-27 · BE-USERS · File mẫu import dùng tên giả

**Đã làm** (nhánh `fix/BE-USERS-mau-import-ten-gia`; Duy 27/11: không lấy tài khoản thật làm ví dụ): dòng mẫu có userName trong file mẫu import (CSV, XLSX) đổi từ Cao Thành Duy / AGVS.CT-Duy sang tên giả Lê Minh Khoa / AGVS.LM-Khoa.
**Kiểm tra**: build, test 341/341.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-27 · BE-RESULTS (sửa 2) · Giảng viên chỉ thấy kết quả bài mình giao; Unity tính bài giao từ lần giao gần nhất

**Đã làm** (nhánh `fix/BE-RESULTS-giang-vien-chi-bai-giao`; Duy 27/11: giảng viên chỉ nên thấy kết quả học viên lớp mình đã giao bài, Manager thấy hết cả ngoài lớp; lớp khác giao lại bài đã làm thì phải làm lại)
- W-12 / tóm tắt / xuất file: giảng viên không còn dòng tự luyện ngoài lớp (chỉ Training Manager). Chi tiết phiên, đường đi: giảng viên chỉ xem phiên bài giao (ASSIGNED) của học viên lớp mình. "Đang tập": giảng viên chỉ thấy phiên bài giao.
- `/client/exercises` `assigned` (dòng gộp nhiều lớp cùng phiên bản): tính lượt từ lần giao **gần nhất** (trước: sớm nhất), nên lớp mới giao lại bài cũ thì thẻ ở Unity về "chưa làm". ERD v7.0 không gắn enrollment với lớp (duy nhất theo học viên × phiên bản × loại) nên tách theo mốc thời gian giao.
- `/me/history` `learnedScenarios`: chỉ bài học có lượt hoàn thành (trước: có lượt bất kỳ, kể cả bỏ dở) — Unity ghép vào thẻ "Đã học" ở S-09.
**Kiểm tra**: build 0 warning; test 341/341 (thêm `Lop_khac_giao_lai_bai_da_lam_thi_hoc_vien_phai_lam_lai`; đổi 2 test phạm vi giảng viên); format sạch.
**Thay đổi hợp đồng API**: không đổi field; giảng viên xem phiên tự luyện → 403.
**Ảnh hưởng Agent-Rules**: 01 §8 (Kết quả); 03.

### 2026-11-27 · BE-RESULTS (sửa) · Bài giao của lớp chỉ tính lượt từ lúc lớp giao bài

**Đã làm** (nhánh `fix/BE-RESULTS-luot-theo-lop`; Duy 27/11: tạo lớp, thêm học viên, giao bài xong thì học viên đã có kết quả dù chưa làm — bài từng làm ở lớp khác / trước khi giao vẫn mang điểm sang): enrollment ASSIGNED dùng chung theo học viên × phiên bản (BR-27) nên số liệu nay tính lại từ các phiên. `Results/AttemptStats` (lượt, điểm cao nhất, trạng thái, trễ, lần gần nhất, phiên tính điểm / gần nhất) chỉ lấy lượt bắt đầu từ mốc giao. W-12 dòng bài giao (`ClassRowsAsync`) dùng mốc `ClassExercise.CreatedAt` của lớp đó, kể cả lỗi hay gặp và lọc kết quả / thời gian; cột "Đạt / học viên" ở W-11 (`CountPassedAsync(…, since)`); `/client/exercises` `assigned` dùng mốc giao sớm nhất của dòng gộp (`TraineeAssignmentDto.AssignedAt`, `Attempts`). Dòng tự luyện giữ nguyên. Truy vấn lượt dùng chung `AttemptQuery` (IResultRepository + IClassRepository).
**Kiểm tra**: build 0 warning; test 340/340 (thêm `Lop_moi_giao_lai_bai_da_lam_chi_tinh_luot_tu_luc_giao`; 2 test cũ thêm phiên vì số liệu không còn đọc cột enrollment); format sạch. API + Postgres dev: học viên đã làm 4 lượt (75 điểm) ở K19-A, lớp mới giao lại cùng bài → W-12 lớp mới NOT_STARTED 0 lượt, W-11 0/1.
**Còn lưu ý**: Unity gộp bài giao cùng phiên bản ở nhiều lớp thành một thẻ (QA-M4) nên thẻ tính từ mốc giao sớm nhất.
**Thay đổi hợp đồng API**: không đổi field; giá trị số liệu bài giao đổi ý nghĩa (từ lúc giao).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-27 · BE-ATTEMPTS · W-12 mở lượt điểm cao nhất, W-13 có các lượt làm

**Đã làm** (nhánh `feature/BE-ATTEMPTS-cac-luot-lam`; Duy 27/11: giảng viên nhận xét xong không thấy lại — dòng W-12 luôn mở lượt mới nhất nên học viên làm thêm lượt là nhận xét ở lượt trước "mất"; lọc theo lớp bấm bài học viên làm nhiều lần thì ra lượt mới nhất chứ không phải lượt cao nhất): `IResultRepository.ListAttemptsAsync` (mọi lượt đã kết thúc của enrollment, cũ trước, có cờ đã nhận xét). `TraineeResult.bestSessionId` = lượt tính điểm (điểm cao nhất, bằng điểm thì lượt sau — BR-27); `lastSessionId` giữ. `SessionDetail.attempts` = các lượt của cùng học viên × cùng bài (số thứ tự, điểm, kết quả, trễ, có nhận xét, `isBest`, `isLatest`). Nhận xét vẫn gắn từng lượt.
**Kiểm tra**: build 0 warning; `ResultServiceTests` 35/35 (thêm `Dong_mo_luot_diem_cao_nhat_chi_tiet_co_cac_luot_lam`). API local: học viên 3 lượt (63 / 84 / 89) → `bestSessionId` lượt 89, `attempts` 3 dòng đánh dấu đúng.
**Thay đổi hợp đồng API**: contract.28 — `TraineeResult.bestSessionId`, `SessionDetail.attempts`, schema `SessionAttempt` (chỉ thêm field).

### 2026-11-27 · BE-ASSIGN · Không giao bài học quy trình cho lớp

**Đã làm** (nhánh `fix/BE-ASSIGN-khong-giao-bai-hoc`; Duy 27/11: chỉ cho giao bài tập, bài học làm xong không hiện trên Web): `AssignmentService.AssignAsync` từ chối bài `purpose = LEARN` → 400 `VALIDATION_FAILED`, `details[field=exerciseId]`. Bài học chạy chế độ học (enrollment LEARN), phiên ASSIGNED không nhận bài học nên bài giao loại này không bao giờ có kết quả ở W-12. Bài giao bài học đã tạo trước đây không bị đụng.
**Kiểm tra**: build, `ClassServiceTests` 47/47 (thêm `Khong_giao_bai_hoc_quy_trinh_cho_lop`).
**Thay đổi hợp đồng API**: không đổi field; `POST /classes/{id}/assignments` thêm trường hợp 400.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-27 · BE-DEMO (sửa) · Lý do trả lại của bài demo sửa được trên W-08

**Đã làm** (nhánh `fix/BE-DEMO-ly-do-tra-lai`; Duy 27/11: bài bị trả lại bảo thêm CHAIN_UNSTABLE ở giai đoạn 2 nhưng không thấy chỗ thêm): bài "Kéo dolly đường công vụ — K18-B" (nhân bản EX05-F4D) có giai đoạn 2 là S02-F4D khởi động — kịch bản không cho loại lỗi này, còn giai đoạn 4 – 5 đã có sẵn, nên lý do không sửa được. Seed giờ bỏ quy tắc tuỳ chọn CHAIN_UNSTABLE ở giai đoạn 3 (S09-F4D nối rơ-moóc) trước khi nộp (`SaveDraftAsync`), lý do trả lại ghi đúng giai đoạn 3 và tên loại lỗi như trên giao diện.
**Kiểm tra**: build 0 warning; seed CSDL trống (64 học viên, 578 phiên): bài RETURNED, giai đoạn 3 không có CHAIN_UNSTABLE và kịch bản S09-F4D cho thêm (OPTIONAL).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-27 · BE-MANUAL · Giáo trình theo bản, nạp PDF trên Portal, tham chiếu bài suy từ kịch bản

**Đã làm** (nhánh `feature/BE-MANUAL-pdf-ban-giao-trinh`; Duy 27/11: tham chiếu giáo trình phức tạp và cứng, kịch bản có tham chiếu rồi thì bài không gõ lại; mỗi bộ kịch bản theo một bản giáo trình (lần ban hành, ngày), giáo trình mới thì có bộ kịch bản mới; tải PDF lên Portal, không tạo ảnh)
- `ManualPdfReader` (PdfPig): chuyển `tools/manuals/build_manuals.py` sang C# — lần ban hành / sửa đổi / ngày ở đầu trang, bookmark → chương + mục cấp 2, mục sâu dò theo dòng tiêu đề đậm, phụ lục M-095 đánh số lại (`PL3:3.5`), số trang in "Trang: 8-21", khung tiêu đề, tìm câu trích (đoạn văn, ô bảng). Gom chữ theo baseline (Word tách mảnh cùng dòng). So với 2 gói cũ: M-095 92 mục, M-096 313 mục, trang / tiêu đề / khung / số trang in khớp 100 %, câu trích tìm được 104/104 như cũ.
- Mỗi `syllabi` là một bản (index duy nhất `code, issue, revision`, migration `ManualPdfPerEdition`: bỏ `manual_pages.image_path/sha256`, thêm `manual_editions.pdf_path`, xoá các lần nạp ảnh cũ). `ManualService`: `ListAsync` (bản, số kịch bản ACTIVE, đã có PDF, mới nhất), `PreviewAsync` (đọc PDF ~2 giây, giữ 30 phút), `ConfirmAsync` (lưu PDF, trang, mục lục, câu trích; cùng bản thì thay file), `GetFileAsync` (PDF, ETag, Range). Bỏ nạp zip, ảnh trang, `/manuals/usage`; xoá `tools/manuals`.
- Câu trích `ManualQuotes.cs` (108 câu, chép từ gói ảnh 25/11 — file Excel cũ không còn cần).
- Tham chiếu của bài suy từ kịch bản; mã giáo trình trong chuỗi ứng với bản của kịch bản. `referenceProcedure` không bắt buộc. Bài trộn kịch bản hai bản giáo trình → 400 `stages`. `ExerciseSummary.outdatedSyllabus`, `ScenarioSummary/Scenario.syllabusEdition`.
**Kiểm tra**: build 0 warning, `dotnet test` 337/337 (thêm: không trộn bản giáo trình, quy trình tham chiếu để trống), format sạch, openapi không thêm lỗi lint. API local: preview + confirm 2 PDF thật (M-095 104 trang, M-096 239 trang), tải file 200 `application/pdf`, tham chiếu EX03-F16D có nhãn bản giáo trình, 27 câu trích có khung.
**Thay đổi hợp đồng API**: contract.27.
**Ảnh hưởng Agent-Rules**: 01 §2, §8; 03. `deploy/README.md`, `docs/api/README.md`.
**Sau khi triển khai**: nạp lại 2 PDF ở trang Giáo trình (migration xoá các lần nạp ảnh cũ).

### 2026-11-27 · BE-DEMO · Tên đăng nhập AGVS.CT-Duy, tài khoản nhóm và dữ liệu demo giống thật

**Đã làm** (nhánh `feature/BE-DEMO-tai-khoan-du-lieu`; Duy 27/11: tên đăng nhập có cấu trúc AGVS.CT-Duy, admin chỉ nhập họ tên + email; xoá hết dữ liệu, làm bộ dữ liệu mới giống hệ thống thật)
- **Tên đăng nhập**: `Common/UsernameGenerator` (bỏ dấu, Đ → D, chữ đầu họ + đệm tối đa 4, tên một chữ → AGVS.Madonna, trùng thêm số). BR-04 nhận `-`; lưu đúng chữ hoa, tra cứu `lower(username)` + index duy nhất `ix_users_username_lower` (migration `UsernameKeepsCase`, thay `ix_users_username`). `GET /users/username-suggestion`; import để trống userName thì sinh (tránh trùng CSDL và trong file), `usernameGenerated`; mẫu import có dòng để trống.
- **Seed**: `DevSeedService` tạo 5 tài khoản nhóm (`DemoTeam`, không bắt đổi mật khẩu), bỏ cấu hình `Seed:Admin/Manager/…` và bản Launcher giả 0.1.0. `DemoDataService` (chạy cuối `InitializeDatabaseAsync`, `Seed:DemoData`): 3 cán bộ thêm, 62 học viên (có tên trùng → AGVS.NV-An2, tên 4 chữ), 5 lớp (K17 lưu trữ), 17 bài giao (chỉ PRACTICE / tự soạn — phiên ASSIGNED không nhận bài LEARN), 5 bài tự soạn READY / PUBLISHED / RETURNED / PENDING / DRAFT, ~600 phiên (bài giao ~54 % đạt, có nộp trễ, bỏ dở, lỗi nguy hiểm), telemetry 2 giây / mẫu theo `DemoTracks`, 40+ nhận xét giảng viên, LOGIN theo ngày, 2 học viên bị vô hiệu, 1 tài khoản mới chờ đổi mật khẩu. Mọi thao tác qua service thật với `DemoClock`.
- **Nhận xét giảng viên** (Duy 27/11: chỉ người giao bài nhận xét kết quả bài đó): `ResultService.CanCommentAsync` = phiên ASSIGNED + `IResultRepository.IsAssignedByAsync` (người xem đã giao phiên bản bài này, chưa huỷ, cho lớp có học viên); trước đây giảng viên của lớp hoặc mọi Training Manager đều nhận xét được, cả phiên tự luyện. `SessionDetailDto.CanComment`. Dữ liệu demo chỉ nhận xét phiên bài giao bằng người giao.
- **Sửa lỗi W-12**: tỉ lệ đạt theo bài coi bài học COMPLETED là đạt (trước đó dòng tự luyện LEARN luôn 0 % kéo "Tỉ lệ đạt chung" xuống 27 %).
- `docker-compose.prod.yml` / `.env.example`: bỏ `SEED_*_USERNAME/EMAIL`, thêm `SEED_DEMO_DATA`; `deploy/README.md` §3, §9 (làm lại dữ liệu demo).
**Kiểm tra**: build 0 warning, `dotnet test` 335/335 (thêm test sinh tên, gợi ý, import tự sinh, seed nhóm, tỉ lệ đạt bài học, quyền nhận xét), format sạch. Postgres Docker: CSDL trống → migrate + seed 35 giây (64 học viên, 5 lớp, 607 phiên); đăng nhập `agvs.admin` / `AGVS.CT-DUY` được, Trainee vào Portal 403; gợi ý `Cao Thành Duy` → `AGVS.CT-Duy2`; Web W-02, W-03, W-12 (78 % đạt chung), W-13 đường chạy trên bản đồ.
**Thay đổi hợp đồng API**: contract.26.
**Ảnh hưởng Agent-Rules**: 01 §3, §5; 03.

### 2026-11-27 · BE-ADMIN · Không tạo thêm Quản trị viên; đếm lượt tải Launcher

**Đã làm**: `POST /users` và `PUT /users/{id}/role` từ chối vai trò ADMIN (VALIDATION_FAILED) — tài khoản Quản trị viên chỉ có từ `BootstrapAdminService`. Cột `client_releases.download_count` (migration `AddReleaseDownloadCount`): `GET /downloads/{app}/{version}/{file}` cộng 1 khi tải từ đầu file (không Range hoặc `bytes=0-`; tải tiếp đoạn sau không tính), lỗi đếm không làm hỏng lượt tải. `ClientRelease.downloadCount`, `Dashboard.launcherDownloadCount` (Admin: tổng lượt tải mọi bản Launcher).
**Cách test**: `dotnet test` (thêm test chặn tạo / đổi thành Admin, đếm lượt tải, dashboard); chạy API, tải `/downloads/launcher/<ver>/<file>` 2 lần → `GET /dashboard` bằng tài khoản admin có `launcherDownloadCount` = 2.
**Chưa kiểm**: migration trên Postgres thật (Docker Desktop không chạy trên máy làm task).

### 2026-11-26 · BE-EQUIP · Thiết bị kéo đẩy (2 cần kéo, dolly) là mục riêng ở W-04, thông số xe lấy từ Unity

**Đã làm** (nhánh `feature/BE-EQUIP-thiet-bi-keo-day`; Hoàng Nguyễn Thái An: Web chưa có thông tin cần kéo / dolly như Unity S-02 tab "Thiết bị kéo đẩy"):
- `VehicleKind` thêm `Towbar`, `Dolly` (+ `VehicleKinds.IsDrivable`); seed 3 dòng `vehicles` mới (migration `AddTowingEquipment`): `TOWBAR_AERO` (AERO Specialties 2011067, model `Towbar_Aero2011067`), `TOWBAR_HYDRO` (HYDRO TOWA320S20RH1, `Towbar`), `DOLLY_5FT` (`Dolly`).
- `tools/vehicle-components`: đọc thêm `TowbarAeroExploreCatalog.cs` và bảng `Specs` của mục tổng quan → `ReferenceData.VehicleComponents.cs` sinh lại: F16D / F4D 35 bộ phận, mỗi thiết bị 12 (khu vực EXTERIOR, highlight_key = Id Unity không tiền tố) + `UnityVehicleSpecifications` (nguồn rút gọn ≤ 32 ký tự cho `manualSection`).
- `VehicleComponentSeedService`: CSDL cũ → chuyển các dòng `towbar/…` của F16D sang HYDRO, `dolly/…` của F4D sang Dolly (giữ nội dung đã sửa, bỏ tiền tố, đánh lại thứ tự); thêm bộ phận cho xe / thiết bị chưa có; điền thông số cho xe còn `[]` (trước đây cả F16D / F4D trống thông số).
- Thiết bị: ngừng dùng không bị chặn, không tính vào MSG-27; không có trong mã xe giới hạn tốc độ và gói `/client/content`. Migration Down trả bộ phận về xe kéo.
**Cách test**: xoá CSDL dev, chạy API → `GET /vehicles` có 5 mục; `/vehicles/{TOWBAR_AERO}` 12 bộ phận + 6 thông số; F16D 35 bộ phận + 6 thông số. CSDL cũ: chạy API → log "Đã chuyển 24 bộ phận…", HYDRO / Dolly mỗi cái 12, F16D / F4D 35. Ngừng dùng Dolly → được; ngừng dùng F4D rồi F16D → LAST_ACTIVE_VEHICLE. `dotnet test`.
**Đã kiểm**: `dotnet test` 319/319 (thêm test chuyển bộ phận CSDL cũ, điền thông số, ngừng dùng thiết bị).
**Ảnh hưởng Agent-Rules**: 01 (bộ phận xe W-04), 03.

### 2026-11-26 · BE-RESULTS · W-12 có cả lượt tự luyện ngoài lớp, mỗi dòng kèm phiên gần nhất

**Đã làm** (nhánh `feature/BE-RESULTS-tu-luyen`; Duy 26/11: Kết quả học viên nên hiện hết, muốn lọc theo lớp thì mới lọc; thêm lựa chọn không lớp): `ResultService.BuildRowsAsync` gộp `ClassRowsAsync` (như cũ) và `SelfRowsAsync` (enrollment LEARN / PRACTICE đã làm ít nhất một lần, chỉ học viên; giảng viên chỉ thấy học viên các lớp mình — BR-11). `ResultFilter.Source` (All / Class / Self, query `source`); lọc `classId` thì chỉ bài giao. `TraineeResultDto`: `ClassName`, `AssignmentId` nullable, thêm `Kind`, `LastSessionId` (`IResultRepository.LatestSessionIdsAsync`, phiên đã kết thúc mới nhất). Tóm tắt và xuất file dùng cùng dòng; CSV / PDF ghi "Tự luyện" ở cột Lớp. Repository mới `ListSelfEnrollmentsAsync`.
**Kiểm tra**: build 0 warning; test 316/316 — 7 test cũ của W-12 lọc `Source = Class` (giữ ý cũ), thêm 5: mặc định có dòng tự luyện, lọc SELF / lọc lớp, phạm vi giảng viên, `lastSessionId` (chưa làm = null), CSV ghi "Tự luyện".
**Thay đổi hợp đồng API**: có — contract.24.
**Ảnh hưởng Agent-Rules**: 01 §8 (Kết quả); 03.

### 2026-11-26 · BE-NGINX · Nén file tĩnh của Web

**Đã làm** (nhánh `feature/BE-NGINX-nen-file-tinh`; Duy 26/11: Portal trắng tinh lúc mở ngay sau khi build Web — file JS chính 472 KB chưa nén mất 43,6 s từ VPS qua Cloudflare, các lần sau 0,3 s vì Cloudflare đã lưu): nginx bật `gzip` + `gzip_static` (`gzip_vary`, `gzip_proxied any`, mức 6, từ 1 KB) chỉ cho CSS / JS / SVG / manifest (+ HTML), **không** nén JSON của API (phản hồi đăng nhập / làm mới có token — nén trên HTTPS mở đường cho BREACH). `build-web.sh` nén sẵn `.gz` (gzip -9, giữ file gốc) cho JS / CSS / HTML / SVG / JSON trên 1 KB.
**Kiểm tra**: `deploy/nginx/test-nginx.sh` trên Docker — tất cả qua, thêm 6 kiểm tra (JS nén gzip + `Vary`, còn header bảo mật, không nhận gzip thì bản gốc, dùng file `.gz` nén sẵn, API không nén). Nén thử bản build Web thật: JS chính 472 → 153 KB, chunk Portal 441 → 121 KB, chunk 3D 971 → 260 KB, CSS 47 → 11 KB.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §2 (Triển khai); 03. `deploy/README.md` cập nhật.
**Gợi ý cho người làm tiếp**: VPS: `git pull` → `docker compose … up -d` (nạp lại nginx) → `./build-web.sh` (tạo file `.gz`).

### 2026-11-26 · BE-PORTAL · Tách Portal khỏi landing page: nội bộ vào qua agvs-portal

**Đã làm** (nhánh `feature/BE-PORTAL-tach-ten-mien`; Duy 26/11: tách cổng Portal ra khỏi landing page, nội bộ vào qua `agvs-portal.hisoft.vn`): nginx — tên miền chính `agvs.hisoft.vn` mở `/portal…` hoặc `/login` thì 301 sang `https://agvs-portal.hisoft.vn` giữ đường dẫn (`map $site_only`, `location ~ ^/(portal|login)(/|$)`); `agvs-portal` giữ như cũ (`/` → `/portal`). `build-web.sh` đọc `SITE_DOMAIN` trong `deploy/.env`, build Web với `VITE_SITE_URL=https://<SITE_DOMAIN>` để nút "Trang chủ" / tải Launcher trong Portal về đúng landing. Web (PR AGVS-Web) bỏ nút Portal ở landing.
**Kiểm tra**: `deploy/nginx/test-nginx.sh` trên Docker máy dev — tất cả qua, thêm 5 kiểm tra (`agvs /portal/users?page=2` → 301 `https://agvs-portal.hisoft.vn/portal/users?page=2`, `/login` chuyển, `agvs-portal /login` trả Web, `/portalx` không chuyển).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §2 (Triển khai); 03. `deploy/README.md` cập nhật.
**Gợi ý cho người làm tiếp**: VPS: `git pull` → `docker compose … up -d` (nạp lại nginx) → `./build-web.sh` (build Web có `VITE_SITE_URL`).


### 2026-11-26 · QA-1126 · Sửa lỗi từ đợt kiểm thử toàn bộ (H1, H2, M1 – M4)

**Đã làm** (nhánh `fix/QA-1126-dong-thoi-gioi-han-dang-nhap`, báo cáo `_qa/QA_ToanBo_2026-11-26.md` ở thư mục dự án):
- **H1 — 500 khi thao tác đồng thời**: tạo / nhân bản bài vấp khoá `exercises.code` (mã EX = lớn nhất + 1) thì lấy mã mới và lưu lại (tối đa 5 lần, `ExerciseService.SaveNew`); vào lớp cùng lúc vấp khoá `class_members` → 422 `ALREADY_MEMBER`; giao bài cùng lúc vấp khoá (lớp, phiên bản) → 409 `DUPLICATE`; `Save` của ExerciseService / ClassService đổi mọi `UniqueViolationException` còn lại thành 409 `DUPLICATE`.
- **H2 — cả phòng học chung một IP bị 429**: giới hạn đăng nhập theo IP đọc từ `RateLimit:LoginPerMinute` (mặc định 60, trước là 10); đổi vé Unity có giới hạn riêng `RateLimit:TicketPerMinute` (mặc định 120, policy `ticket`), không ăn chung lượt với đăng nhập. Dò mật khẩu một tài khoản vẫn bị khoá 5 lần sai / 15 phút (BR-01).
- **M1**: giới hạn tốc độ của bài không vượt `maxSpeedKmh` mục tiêu của kịch bản (trước chỉ so với vùng nhanh nhất của xe → bài đẩy lùi cho 25 km/h); công thức `SpeedCap` giống `ContentSeedService.MaxSpeed` (bài = stage nhanh nhất, không vượt vùng nhỏ nhất).
- **M2**: `stages[i].routeCode` / `startPointCode` phải thuộc tuyến / điểm xuất phát của kịch bản (lấy từ mục tiêu, như W-06) → 400 theo field; kịch bản chưa khai báo thì không kiểm.
- **M3**: `CurrentApproved` chỉ theo `current_version_id`, không lùi về bản duyệt cũ (ngừng dùng bản hiện hành → bài không còn bản để giao); chỉ publish được bản hiện hành; publish bản mới rút bản PUBLISHED cũ về READY (mỗi bài một bản cho luyện tập).
- **M4**: `ListForTraineeAsync` gộp bài giao cùng phiên bản ở nhiều lớp thành một dòng (đại diện = hạn sớm nhất, `className` ghép "Lớp A, Lớp B"); enrollment dùng chung theo phiên bản như cũ.
**Kiểm tra**: build 0 warning; test 311/311 (thêm 10 ca `QA_*`); e2e `_qa/e2e/agvs-e2e.mjs` trên Postgres dev 301/301 (trước 295/301): 6 bài tạo song song ra 6 mã khác nhau, 3 lần vào lớp song song 1 thành công 2 × 422, 2 lần giao song song 201 + 409; 62 lần đăng nhập sai liên tiếp thì 429 sau lần 60 mà đổi vé vẫn xử lý.
**Thay đổi hợp đồng API**: có — contract.23.
**Ảnh hưởng Agent-Rules**: 01 §6 (`RATE_LIMITED`); 03.
**Gợi ý cho người làm tiếp**: VPS có thể đặt `RateLimit__LoginPerMinute` nếu phòng học đông hơn. Bài đã ngừng dùng bản hiện hành mà còn bản READY cũ thì không giao được nữa — Training Manager sửa bài để duyệt bản mới. SDD v7.0 dòng "10 logins per minute per address" cần sửa ở lần cập nhật báo cáo tới.

### 2026-11-25 · BE-SEVERITY · Mức độ lỗi 5 mức, suy từ điểm trừ

**Đã làm** (nhánh `feature/BE-SEVERITY-thang-5-muc`; Duy: mức Nhẹ / Nặng / Nghiêm trọng không cho chỉnh, tự theo điểm — 1–5 Nhẹ, 6–10 Nặng, 11–30 Rất nặng, > 31 Nghiêm trọng vẫn làm tiếp, Nguy hiểm 100 đánh rớt): enum `Severity` thêm `Severe`, `Serious` (giữa `Major` và `Critical`, tên ≤ 8 ký tự nên không cần migration); `Exercises/SeverityScale.Of(penalty, critical)`; `ExerciseService` lưu mức theo thang (bỏ lỗi "va chạm tàu bay luôn CRITICAL" vì giờ tự đặt); `RuleTemplates.Build`, `ruleOptions[].severity`, mức mặc định của `SessionScorer` khi stage không có quy tắc cùng loại đều theo thang; `SyncRulesAsync` so cả mức độ.
**Quyết định**: chỉ `Critical` (Nguy hiểm) đánh rớt như cũ; Nghiêm trọng là mức trừ nhiều. Nguy hiểm theo cờ `critical` của score_rules (W-06), không theo điểm 100 — Duy: Nghiêm trọng chỉnh lên 100 vẫn làm tiếp. Unity vẫn gửi vi phạm MINOR / MAJOR / CRITICAL, máy chủ chỉ nâng mức như trước.
**Kiểm tra**: build 0 warning; test 290/290 (EM05 đổi: gửi Nặng cho va chạm tàu bay → lưu Nguy hiểm; 5 ca thang 5 / 6 / 10 / 11 / 30; 31 và 100 không critical → Nghiêm trọng, 100 critical → Nguy hiểm). Postgres dev: khởi động "29 bài định sẵn có phiên bản mới"; bài học S07 v5: va chạm tàu bay 100 Nguy hiểm, bước 10 Nặng, quá tốc 15 Rất nặng; EX03-F16D phanh tay 5 Nhẹ.
**Thay đổi hợp đồng API**: có — contract.21.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: VPS khởi động bản này thì 29 bài định sẵn lên phiên bản mới. Unity: `ExercisePlan.Severity` nên hiểu `SEVERE` / `SERIOUS` (hiện rơi về Nhẹ, chỉ sai chữ trên HUD).

### 2026-11-24 · BE-PENALTY · Điểm trừ riêng theo kịch bản

**Đã làm** (nhánh `feature/BE-PENALTY-diem-tru-theo-kich-ban`; Duy: trang riêng chỉnh điểm trừ theo từng kịch bản): mỗi mục `scenarios.rule_options` có thêm `penalty` (không cần migration, cột jsonb); `ScenarioRuleOptionDto.Penalty`; `CatalogService.UpdateRulePenaltiesAsync` (chỉ loại lỗi của kịch bản, trong khoảng score_rules, không lặp, rowVersion, audit SCENARIO_SAVED kèm loại lỗi đổi); `Seed/ScenarioPenaltyService` + `PUT /scenarios/{id}/rule-penalties` (Training Manager) lưu xong chạy lại seed nội dung để bài định sẵn dùng kịch bản lên phiên bản mới; `ContentSeedService.Rules` lấy điểm trừ của kịch bản, `SyncRulesAsync` so cả điểm trừ.
**Quyết định**: danh sách gửi lên là đầy đủ (loại lỗi không có / null / bằng mặc định → theo mặc định score_rules), nên đổi mặc định ở W-06 thì kịch bản chưa chỉnh riêng vẫn theo. Endpoint riêng thay vì thêm vào `PUT /scenarios/{id}` vì lưu xong phải đồng bộ bài định sẵn. Bài định sẵn đổi phiên bản thì kết quả tốt nhất của phiên bản cũ không hiện ở phiên bản mới (như BE-RULES).
**Kiểm tra**: build 0 warning; test 284/284 (2 mới: lưu + bằng mặc định không lưu + bài định sẵn dùng điểm trừ + danh sách rỗng về mặc định; ngoài khoảng / ngoài kịch bản / va chạm tàu bay khác 100 → 400, rowVersion cũ 409). Postgres dev: instructor 403; OVERSPEED 99 → 400 "Điểm trừ phải từ 5 đến 30"; OVERSPEED 15 → 200 (2,7 giây), log "3 bài định sẵn có phiên bản mới" (bài học S07-F16D, EX03-F16D, EX04-F16D), bài học S07 v3 có OVERSPEED 15; gửi lại rowVersion cũ → 409.
**Thay đổi hợp đồng API**: có — contract.20.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-24 · BE-RULES (sửa) · Lỗi Nghiêm trọng Unity báo không bị hạ mức trên máy chủ

**Đã làm** (nhánh `fix/BE-RULES-muc-do-nghiem-trong`): `SessionScorer` lấy mức độ = mức cao hơn giữa quy tắc của stage và mức client gửi. Trước đây luôn lấy mức của quy tắc, nên lỗi bài học Unity đánh giá Nghiêm trọng (đỗ sai không chỉnh, rời ghế khi máy nổ, đi dưới cánh tàu bay…) mà quy tắc cùng loại chỉ mức Nặng thì Unity báo không đạt còn máy chủ chấm đạt.
**Quyết định**: chỉ nâng, không hạ — client không tự làm nhẹ lỗi được (BR-17); báo nặng hơn chỉ làm chính lượt đó không đạt. Điểm trừ vẫn theo quy tắc.
**Kiểm tra**: test 282/282 (1 mới, hỏng khi bỏ phần sửa); format sạch.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-24 · BE-RULES · Quy tắc chấm điểm theo kịch bản

**Đã làm** (nhánh `feature/BE-RULES-quy-tac-theo-kich-ban`; Duy: quy tắc chấm đi theo kịch bản, có bắt buộc / tuỳ chọn, không thêm được quy tắc của xe khác vào): bảng quy tắc 19 kịch bản (`ReferenceData.ScenarioRules.cs`, rà từ Unity bằng `tools/scenario-rules/scan.cjs`, gộp cả "bản 2" của bài học); cột `scenarios.rule_options` (migration `AddScenarioRuleOptions`); `ScenarioDto.ruleOptions`; `ExerciseService` từ chối loại lỗi ngoài bảng (thông báo theo điều kiện: đèn chỉ khi đêm / mưa / sương, xử lý sự cố chỉ khi có sự cố), báo thiếu quy tắc bắt buộc khi nộp; `RuleTemplates`; 29 bài định sẵn dùng quy tắc theo bảng (trước 5 quy tắc chung) và tự lên phiên bản mới khi lệch (`SyncRulesAsync`).
**Quyết định**: COLLISION_CRITICAL bắt buộc mọi kịch bản (BR-16); TIME_LIMIT là quy tắc Critical luôn cho thêm (Unity nay ghi lỗi TIME_LIMIT khi hết giờ, FIX-RULES). Trước đây F4D không ghi LIGHTS — Unity đã thêm cho S03 – S10 F4D (S01 / S02 không lái nên không có).
**Kiểm tra**: build 0 warning; test 281/281 (3 mới: loại lỗi ngoài bảng bị từ chối, đèn / xử lý sự cố theo điều kiện, thiếu bắt buộc); Postgres dev: khởi động lần đầu "29 bài định sẵn có phiên bản mới", khởi động lại không tạo thêm; S01-F16D v2 không còn OVERSPEED; EX04-F4D (đêm, sự cố) có LIGHTS + EMERGENCY_TIMEOUT; POST bài S01 kèm OVERSPEED → 400.
**Còn treo**: (đã sửa cùng ngày — mức Nghiêm trọng Unity gửi không bị hạ).
**Thay đổi hợp đồng API**: có — contract.19.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: VPS khởi động lại API sẽ tạo phiên bản mới cho 29 bài định sẵn (kết quả tốt nhất của phiên bản cũ không hiện ở phiên bản mới). Trang riêng chỉnh điểm trừ theo kịch bản chưa làm.

### 2026-11-24 · BE-FIX · Lọc danh sách bài tập theo loại

**Đã làm** (nhánh `feature/BE-FIX-loc-bai-tap-theo-loai`; Duy rà Web: W-07 trộn 19 bài học với bài luyện tập): `ListExercisesRequest.Purpose`, `GET /exercises?purpose=` (đọc bằng `QueryEnum.Parse`).
**Kiểm tra**: build Release 0 warning; test 278/278 (thêm kiểm lọc LEARN / CUSTOM vào test danh sách); format sạch. Postgres dev qua Web: `purpose=PRACTICE` → 10 bài, `LEARN` → 19 bài.
**Thay đổi hợp đồng API**: có — contract.18.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-24 · BE-REF (phần 2) · Ảnh trang giáo trình + API tham chiếu của bài tập

**Đã làm** (cùng nhánh `claude/project-thread-jvrr83`; Hoàng chọn lưu ảnh trang trên VPS, chỉ trang được dùng):
- `tools/manuals/build_manuals.py`: đọc PDF (mục lục từ bookmark + dò mục sâu trong thân trang, số trang in "Trang: X-Y", lần ban hành mới nhất ghi ở đầu trang), lấy mục đang được trích từ `GET /manuals/usage`, xuất WebP 1600 px các trang của mục (± 1 trang; mục > 12 trang không ghi trang cụ thể thì chỉ 3 trang đầu) + khung tiêu đề + câu trích theo cột "Từ khóa tìm nhanh" của file Excel kịch bản. Kết quả hiện tại: M-095 58 / 104 trang (9 MB), M-096 84 / 239 trang (13 MB), 92 + 313 mục, 108 câu trích (4 câu không có trong PDF: §3.5, §3.6 thân giáo trình M-095 không có, 2 ô bảng §5.2.2).
- DAL: 4 bảng `manual_editions`, `manual_pages`, `manual_sections`, `manual_quotes` (migration `AddManualPages`), `IManualRepository`.
- BLL `Modules/Manuals`: `ManualReferenceParser` (tách chuỗi tham chiếu tự do), `LocalManualStorage` (`Manuals:Root`), `ManualService` (nạp zip: kiểm manifest, mã giáo trình, tên file, ảnh WebP thật, cùng lần ban hành thì thay và xoá thư mục ảnh cũ sau khi lưu CSDL; audit `MANUAL_UPLOADED`; tham chiếu của phiên bản bài: quy trình tham chiếu, mục của kịch bản từng giai đoạn, bước bắt buộc, nguồn quy tắc; mục không có trong mục lục → mục cha).
- API `ManualEndpoints` (contract.22). Docker: volume `manuals-data` → `/data/manuals`.

**Quyết định**: không chuẩn hoá chuỗi tham chiếu thành bảng — tách lúc đọc để Training Manager vẫn sửa chữ như cũ; mục lục lưu cả cuốn (vài trăm dòng) để tìm mục cha, ảnh chỉ trang được dùng. Ảnh cần đăng nhập Portal (giáo trình nội bộ), cache `private` theo SHA. PDF không lên VPS, không commit.
**Kiểm tra**: build 0 warning; test parser 12 mới (mọi chuỗi seed ra mục đúng dạng); Postgres 16: migrate, nạp 2 gói 200 (nạp lại thay thư mục cũ), sai gói / sai giáo trình 400, ảnh trang 200 `image/webp` + ETag, If-None-Match 304, trang chưa có ảnh 404, không token 401, Admin xem tham chiếu 403, giảng viên nạp gói 403; tham chiếu bài S07-F16D: §2.5.2, §8.5, §8.5.2, §8.5.3, §8.6 đủ trang + khung tiêu đề, 7 chỗ dùng ở §8.5.3, 5 nguồn SRS.
**Thay đổi hợp đồng API**: có — contract.22.
**Ảnh hưởng Agent-Rules**: 01 §2, §8; 03.
**Gợi ý cho người làm tiếp**: lên VPS: chạy migration, `curl /manuals/usage`, chạy script trên máy có PDF, nạp 2 zip (README `tools/manuals`). Đổi tham chiếu sang mục mới thì xuất lại.

### 2026-11-24 · BE-REF · Sửa tham chiếu giáo trình theo bản PDF M-095 02/01, M-096 03/00

**Đã làm** (nhánh `claude/project-thread-jvrr83`; Hoàng: lấy PDF làm chuẩn, sửa các reference tương ứng): đối chiếu mọi mục giáo trình trong dữ liệu tham chiếu (giáo trình, mục của 19 kịch bản, 168 bước, nguồn vùng tốc độ) với mục lục và tiêu đề trong 2 PDF. Sửa: M-095 Ban hành 02 / Sửa đổi **01**, 20/05/2025 (trước ghi 02/00, 30/10/2023); S07-F16D mục **8.5** (M-096 03/00: 8.4 là ngắt kết nối, đẩy lùi là 8.5); bước "Nhả phanh tay" S08-F4D → M-095 §3.3 (thân giáo trình không có §3.6); 2 bước nối / tháo dolly S09-F4D bỏ "§3.5" (chỉ có ở Phụ lục 3); nguồn vùng tốc độ trỏ đúng mục có con số: F4D đường công vụ 20 km/h → §5.2.2 b) tr. 5-10, gần tàu bay 5 km/h → §5.2.2 b) tr. 5-8, F16D không tải 25 km/h → M-096 §8.1.2 b), tiếp cận nối cần 5 km/h → §8.3.2, đẩy lùi 5 km/h → §8.2.2 tr. 8-8. Migration `FixManualReferencesFromPdf` (dữ liệu tham chiếu + SQL: bài đã tạo có stage S07-F16D đổi "mục 8.4" → "mục 8.5" trong quy trình tham chiếu và nguồn quy tắc; vùng tốc độ chỉ đổi nguồn khi còn giữ nguồn cũ, giữ chỉnh sửa của Training Manager).
**Quyết định**: chỉ sửa chỗ sai mục / không tồn tại; số "bước", "gạch", "mục" bên trong một mục chưa đối chiếu từng dòng. Bước kịch bản sinh từ code Unity: sửa ở đây thì phải sửa cả lớp bài học Unity, nếu không lần xuất lại sẽ đưa chữ cũ về.
**Kiểm tra**: build Release 0 warning; test 278/278; format sạch; `has-pending-model-changes` sạch. Postgres 16 (máy dựng): CSDL trống migrate + seed 29 bài → Down về `AddVehicleComponentStatus` (giá trị cũ, 12 quy tắc "mục 8.4") → Up (giá trị mới, "8.4.1" của S09-F16D giữ nguyên); `GET /syllabi` trả 02/01 2025-05-20, `/speed-limits` nguồn mới, không token 401.
**Thay đổi hợp đồng API**: không (chỉ dữ liệu).
**Ảnh hưởng Agent-Rules**: 03.
**Gợi ý cho người làm tiếp**: sửa tương ứng trong lớp bài học Unity (S08-F4D bước nhả phanh tay, S09-F4D nối / tháo) và trang drawio S07-F16D nếu còn ghi 8.4.

### 2026-11-24 · BE-U16 · Bộ phận xe lấy từ danh mục Unity

**Đã làm** (nhánh `feature/BE-U16-bo-phan-xe-tu-unity`; Duy: W-04 tab Bộ phận đang trống, lấy thông tin từ Unity): `tools/vehicle-components/parse.cjs` đọc `F16DExploreCatalog.cs`, `TowbarExploreCatalog.cs`, `F4DExploreCatalog.cs`, `DollyExploreCatalog.cs`; `gen.cjs` sinh `ReferenceData.VehicleComponents.cs` (94 bộ phận: mã, tên, vùng EXTERIOR / CABIN / EXTERNAL_EQUIPMENT, vị trí, chức năng = Summary, thao tác = Usage, kiểm tra, an toàn; `highlight_key` = Id bộ phận Unity, thiết bị đi kèm có tiền tố `towbar/`, `dolly/`; bỏ mục `tong_quan`). `VehicleComponentSeedService` chạy sau `ContentSeedService` trong `DatabaseInitializer`, chỉ thêm vào xe chưa có bộ phận.
**Quyết định**: seed lúc khởi tạo thay vì migration HasData để Training Manager sửa / xoá bộ phận trên W-04 mà khởi động lại không bị ghi đè hay thêm lại.
**Kiểm tra**: build Release 0 warning; test 276/276 (2 mới: thêm 47 + 47, key duy nhất, vùng đúng; xe đã có bộ phận thì giữ nguyên, chạy 2 lần không nhân đôi); format sạch. API với Postgres dev: log "Đã thêm 94 bộ phận"; `GET /vehicles/{F16D}` 47 bộ phận (19 ngoài, 16 cabin, 12 towbar), F4D 47; không token 401.
**Thêm (cùng ngày, Duy: bỏ nút thêm bộ phận, đổi xoá thành ngừng dùng)**: cột `vehicle_components.status` (migration `AddVehicleComponentStatus`, mặc định Active; lệch ERD v7.0 có chủ ý), `SetComponentStatusAsync` + `PUT /vehicles/{id}/components/{componentId}/status` (audit VEHICLE_SAVED, đặt lại cùng trạng thái thì không ghi), `/client/content` bỏ bộ phận RETIRED. API thêm / xoá bộ phận vẫn giữ (Web không dùng nữa). Test 278/278 (2 mới); gọi thử qua Web proxy: ngừng dùng `banh_xe` → gói client F16D còn 46, dùng lại → ACTIVE, không token 401.
**Thay đổi hợp đồng API**: có — contract.17.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: đổi danh mục ở Unity thì chạy lại 2 script (cách dùng ở đầu `parse.cjs`); CSDL đã có bộ phận thì phải xoá bộ phận của xe trước để seed lại.

### 2026-11-21 · BE-U15 · Điểm xuất phát theo cảnh Unity: stand 20 / stand 30 thay stand 12

**Đã làm** (nhánh `feature/BE-U15-diem-xuat-phat-stand-20`; Duy 21/11: bài tập chạy trên cảnh bài học Unity, dữ liệu ghi stand 12 trong khi cảnh đặt A320 ở stand 20): bản đồ TSN-APRON `stands` = STAND-20, STAND-30; điểm xuất phát `STAND-20-NOSE`, `STAND-30-NOSE` (kéo tiến) thay `STAND-12-NOSE`; mục tiêu S06 / S07 / S09-F16D → `STAND-20-NOSE`, S08-F16D → `STAND-30-NOSE`. Migration `StandCodesFromUnityScenes`: dữ liệu tham chiếu + SQL sửa các bài đã tạo (`exercise_stages.start_point_code`, `end_point_code`, `completion_conditions`).
**Quyết định**: Unity không đọc `startPointCode` (cảnh bài học tự đặt xe), sửa để Web / bài soạn mới ghi đúng chỗ A320 trong mô phỏng.
**Kiểm tra**: build 0 warning; test 274/274; format sạch; `dotnet ef migrations script` xem SQL đúng. Chưa chạy migration trên Postgres thật (Docker máy dev không chạy). Nộp thử phiên PRACTICE "Làm quen xe F4D" (4 stage, có bước, 1 lỗi STEP_ORDER) lên VPS bằng trainee_01 → 99 PASSED, stage 2 95 (khớp điểm tạm Unity).
**Thay đổi hợp đồng API**: không (chỉ dữ liệu).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-20 · BE-11 (sửa 5) · VPS tự build bản Web

**Đã làm** (nhánh `feature/BE-11-build-web-tren-vps`; Duy: không chép `dist` từ máy mà để VPS pull về): `deploy/build-web.sh` — đưa clone `/opt/agvs/AGVS-Web` về đúng `origin/<nhánh>` (mặc định develop), `npm ci && npm run build` trong container `node:22-alpine` chạy bằng user hiện tại (dist / node_modules không thành của root, cache npm `~/.cache/agvs-web-npm`), build hỏng (không có `dist/index.html`) thì giữ bản đang chạy, xong thì thay **nội dung** `deploy/web` (không đổi tên thư mục vì nginx bind mount). README §4 viết lại: deploy key thứ hai cho repo Web (`github-agvs-web`), clone, chạy script. `deploy/test-build-web.sh` (CI): repo Web giả, chạy 2 lần → bản mới, file cũ bị xoá, dist đúng chủ, thiếu repo thì báo lỗi không đụng `web/`.
**Kiểm tra**: `bash -n`; CI `deploy-config`.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-20 · BE-11 (sửa 4) · Landing page ở tên miền chính

**Đã làm** (nhánh `fix/BE-11-landing-ten-mien-chinh`; Duy: làm landing page trước): `agvs.hisoft.vn` phục vụ bản Web (landing W-00 ở `/`) + `/api` thay vì chuyển sang Portal; `agvs-portal.hisoft.vn` cùng bản Web, `/` chuyển thẳng `/portal`; `agvs-launcher.hisoft.vn` → `https://agvs.hisoft.vn/#tai-launcher`. `absolute_redirect off` (nginx chỉ thấy HTTP sau proxy Hisoft, chuyển hướng tuyệt đối sẽ đẩy người dùng xuống `http://`). `index.html` không cache. README §4 (chép bản Web lên VPS), §6, bảng tên miền. `test-nginx.sh` thêm 9 kiểm tra.
**Kiểm tra**: `test-nginx.sh` trên Docker Desktop máy dev 39/39; CI.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §2; 03.

### 2026-11-20 · BE-11 (sửa 3) · Thêm proxy nội bộ Hisoft vào danh sách tin cậy

**Đã làm** (nhánh `fix/BE-11-proxy-hisoft`): lên VPS lần đầu, tên miền trả 502 — log nginx: request từ tên miền đến VPS qua `192.168.50.1` (proxy nội bộ Hisoft, không phải IP Cloudflare) nên `PROXY_ONLY` cắt (444). Thêm `nginx/agvs/trusted-proxies.extra` (`192.168.50.1/32`); `update-trusted-proxies.sh` luôn giữ các dải trong file này (trước đây cron hằng tuần chạy không tham số sẽ xoá dải Hisoft → tên miền lại 502), bỏ dòng trùng; 2 file danh sách sinh lại có `192.168.50.1`. README §10, §11.
**Kiểm tra**: trên VPS chạy script với `192.168.50.1/32` → `https://agvs-api.hisoft.vn/api/v1/health` 200 `{"status":"ok"}`. Máy dev: script sinh 23 dải (22 Cloudflare + Hisoft), `bash -n` sạch; CI `test-nginx.sh`.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-20 · BE-11 (sửa 2) · Đặt tên đăng nhập + email tài khoản demo qua cấu hình

**Đã làm** (nhánh `fix/BE-11-tai-khoan-demo`; Duy: tài khoản demo trên VPS là admin_01, manager_01, instructor_01, trainee_01 kèm email)
- `SeedOptions` thêm `Admin`, `Manager`, `Instructor`, `Trainee` (`DemoAccountOptions`: `Username`, `Email`); mặc định giữ `admin`, `manager`, `instructor`, `trainee` không email (máy dev, test không đổi). Tên + email lưu chữ thường; bản Launcher mẫu gắn người đăng theo tên admin mới.
- Kiểm tra lúc khởi động: tên sai BR-04 (có `@`, ngắn, dấu cách), email sai dạng hoặc 2 tài khoản trùng tên → dừng khởi động kèm lỗi rõ, không tạo tài khoản nào.
- `docker-compose.prod.yml`, `.env.example`: biến `SEED_ADMIN_USERNAME`, `SEED_ADMIN_EMAIL`… (8 biến); README §3.

**Quyết định**: tên đăng nhập không có `@` (BR-04, SRS) — dùng phần trước `@` làm tên, địa chỉ đầy đủ làm email. Đăng nhập vẫn bằng tên đăng nhập (không mở đăng nhập bằng email: đổi hợp đồng, ngoài phạm vi).
**Kiểm tra**: build 0 warning; test 274/274 (7 mới: mặc định, đặt tên + email + chữ thường + mật khẩu + người đăng bản Launcher, 3 tên sai luật, email sai / trùng tên, đã có người dùng thì không tạo); format sạch. Chưa gọi thử API thật (máy không có Docker / Postgres).
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-20 · BE-11 (sửa) · nginx theo cách Hisoft: cổng 80, 4 tên miền, chặn gọi thẳng IP

**Đã làm** (nhánh `fix/BE-11-nginx-4-ten-mien`; Hisoft: 4 tên miền deploy ở cổng 80 của VPS, Hisoft tự map lên tên miền)
- Kiểm tra: 4 tên miền `agvs`, `agvs-api`, `agvs-portal`, `agvs-launcher`.hisoft.vn đi qua Cloudflare do Hisoft đặt (IPv6 2606:4700::, `Server: cloudflare`), VPS chưa chạy thì trả trang bảo trì của Hisoft. Gửi thử: 50 MB qua, 101 MB bị Cloudflare trả 413 → **tải lên tối đa 100 MB / request** qua tên miền.
- `deploy/nginx/agvs.conf.template` viết lại: chỉ cổng 80 (bỏ 443, chứng chỉ, chuyển hướng https — Hisoft giữ HTTPS); `agvs-api` → API (chỉ `/api`, `/openapi` và đường khác 404); `agvs-portal` → Web + `/api` (cookie `agvs_rt` SameSite=Strict cần cùng tên miền); `agvs`, `agvs-launcher` → 302 sang Portal; tên miền lạ / gọi bằng IP → cắt kết nối (444); cửa quản trị cổng 8088 (docker chỉ mở 127.0.0.1) không giới hạn kích thước tải lên, có `/openapi` — vào bằng SSH tunnel để tải gói Simulator > 100 MB ở W-15.
- Bảo mật: IP người dùng lấy từ `CF-Connecting-IP` chỉ khi request đến từ dải proxy tin cậy (`nginx/agvs/trusted-proxies.*`, dải Cloudflare) — gọi thẳng IP VPS kèm header giả không lách được rate limit đăng nhập; `PROXY_ONLY=on` cắt mọi request không qua proxy (docker mở cổng không đi qua ufw nên chặn ở nginx); `X-Forwarded-Proto: https` cho Backend; giới hạn 50 request/giây/IP cho `/api` (dồn 200); header bảo mật (HSTS, nosniff, X-Frame-Options DENY, Referrer-Policy, Permissions-Policy, include lại ở location có add_header); `server_tokens off`; log ghi cả IP proxy để dò. `backup.sh` thêm `umask 077` (bản sao lưu chứa hash mật khẩu, trước đó ai trên VPS cũng đọc được). `nginx/update-trusted-proxies.sh` cập nhật dải Cloudflare (cron thứ Hai), nhận thêm dải Hisoft.
- `docker-compose.prod.yml`: biến `API_DOMAIN`, `PORTAL_DOMAIN`, `SITE_DOMAIN`, `LAUNCHER_DOMAIN`, `PROXY_ONLY` thay `AGVS_DOMAIN`; CORS `https://PORTAL_DOMAIN`, `Releases__PublicBaseUrl` `https://API_DOMAIN`; bỏ cổng 443 và thư mục `certs`.
- README viết lại: siết SSH (khoá, tắt mật khẩu, tắt root), fail2ban, tự cập nhật bản vá, ufw chỉ SSH + 80, kiểm tra gọi thẳng IP bị chặn, tải gói lớn qua SSH, dò lỗi proxy.
- CI thêm job `deploy-config`: `docker compose config` + `deploy/nginx/test-nginx.sh` (nginx thật + API giả).

**Quyết định**: Portal giữ `/api` riêng thay vì gọi `agvs-api` (khỏi cookie cross-site, CORS có credentials). Không mở 443 / chứng chỉ trên VPS. Gói > 100 MB tải lên qua SSH tunnel; chia nhỏ file khi tải lên để sau nếu cần.
**Kiểm tra**: máy dev không có Docker → chạy bằng CI (`test-nginx.sh`): cú pháp; PROXY_ONLY=on gọi thẳng → cắt (kể cả giả `CF-Connecting-IP`); qua proxy tin cậy → API nhận IP thật + proto https, `/openapi` 404, Portal + `/api`, 2 tên miền chuyển sang Portal, tên lạ bị cắt, header bảo mật (cả `/assets`), không lộ phiên bản; 101 MB qua tên miền 413, qua cửa quản trị 200; PROXY_ONLY=off IP giả bị bỏ. Chưa chạy trên VPS thật.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §2; 03.
**Gợi ý cho người làm tiếp**: lần đầu lên VPS xem `docker compose logs nginx`: IP sau chữ `via` phải thuộc dải tin cậy; nếu Hisoft có proxy riêng thì `./nginx/update-trusted-proxies.sh <dải>`.

### 2026-11-19 · BE-11 · Triển khai VPS, sửa log lỗi, IP thật sau proxy, BR-05 chặn ở server

**Đã làm**
- Log: `UseSerilogRequestLogging` đứng trước `ExceptionMiddleware`. Trước đó mọi lỗi nghiệp vụ (400 / 401 / 404…) bị ghi `ERR … responded 500` kèm stack trace dù client nhận đúng mã.
- `ForwardedHeaders` (X-Forwarded-For / Proto / Host, `ForwardLimit` 1) chỉ tin proxy trong `ReverseProxy:KnownNetworks`; không đặt thì tắt như cũ. Sau nginx, rate limit đăng nhập tính theo IP người dùng, không gộp cả nhóm vào IP của proxy.
- BR-05 (SR-16, SR-30 còn treo từ BE-03): đăng nhập bằng mật khẩu tạm quá `TempPasswordExpiresAt` → 401 `AUTH_INVALID` (chỉ báo khi mật khẩu đúng). `ValidateAccessAsync` trả `AccessCheck(RejectCode, MustChangePassword)`; middleware `PasswordChangeGate` chặn mọi API ngoài `GET /me`, `PUT /me/password`, refresh, logout bằng 403 `PASSWORD_CHANGE_REQUIRED`.
- `BootstrapAdminService`: CSDL chưa có Administrator ACTIVE và có `Bootstrap:AdminPassword` → tạo Administrator, phải đổi mật khẩu lần đầu. Chạy trong `InitializeDatabaseAsync` sau seed demo.
- Triển khai: `Dockerfile` (sdk → aspnet 10, user `app`, gói phát hành ở `/data/releases`), `.dockerignore`, `deploy/docker-compose.prod.yml` (postgres không mở cổng, api, nginx 80/443 với chứng chỉ Hisoft, seq chỉ 127.0.0.1), `deploy/nginx/agvs.conf.template` (Web tĩnh + `/api`, không giới hạn body, không đệm, chờ 1 giờ), `deploy/.env.example`, `deploy/backup.sh`, `deploy/README.md`.

**Quyết định**: Backend + CSDL + Web cùng một tên miền sau nginx (cookie `agvs_rt`); không mở Postgres ra Internet, thành viên dùng chung CSDL qua API. Task đổi schema vẫn dùng Postgres local; CSDL trên VPS chỉ nhận migration khi đã merge. Chưa làm BR-20 (chụp lại kịch bản lúc duyệt): cần cột ngoài ERD v7.0 và Unity phải đọc bước theo phiên bản bài — chờ Duy quyết.
**Kiểm tra**
- Build 0 warning; test 267/267 (7 mới: mật khẩu tạm hết hạn / còn hạn, hết cờ sau khi đổi, 4 test Administrator đầu tiên); format sạch.
- Hợp đồng: có code cho 91/92 thao tác của `openapi.yaml` (`/health` có chạy nhưng không có trong `/openapi/v1.json`).
- CSDL: DB dev đủ 10 migration, `has-pending-model-changes` sạch. DB trống: 28 bảng trùng tên 28 bảng Physical ERD v7.0; cột khớp, trừ lệch có chủ ý (`row_version` = `xmin`, `current_stage`, `created_at` / `updated_at` kỹ thuật).
- Chạy cả bộ production trên Docker máy dev (chứng chỉ tự ký, `localhost`):
  - Migrate + Administrator đầu tiên + 29 bài định sẵn.
  - HTTP 301 → HTTPS; Web tĩnh; cookie `agvs_rt` Secure + HttpOnly.
  - Admin dùng mật khẩu tạm: `/users` 403 `PASSWORD_CHANGE_REQUIRED`, `/me` 200; đổi mật khẩu xong `/users` 200.
  - Học viên dùng mật khẩu tạm: xin vé / `/client/exercises` 403.
  - Log 400 / 401 / 403 là INF, đúng mã.
  - Rate limit theo IP thật: IP máy dev bị 429 thì máy khác vẫn 401; `X-Forwarded-For` giả bị nginx ghi đè.
  - Gói 50 MB: tải lên 201, tải về SHA-256 khớp, Range 206.
  - Seq chỉ nghe ở 127.0.0.1:8081.
- Trước đó, API develop trên CSDL trống qua 31/31 bước: đăng nhập 4 vai trò, vé Launcher → Unity, nội dung, phiên tập trọn vẹn, telemetry không nhân đôi, nộp lại không tạo phiên mới.

**Thay đổi hợp đồng API**: có — contract.16 (mục "Thay đổi hợp đồng API", README).
**Ảnh hưởng Agent-Rules**: 01 §2, §3, §6, §7; 03.
**Gợi ý cho người làm tiếp**: Duy làm theo `deploy/README.md`; Launcher đổi `VITE_API_URL` sang tên miền thật rồi build lại.

### 2026-11-16 · BE-07 (#92) · Bản phát hành: tải lên, danh sách, rollback, tải gói (W-15, UC-04, UC-05)

**Đã làm**: `ReleaseService`: `ListAsync` (W-15, lọc ứng dụng, phân trang), `PublishAsync` (phiên bản X.Y.Z phải lớn hơn bản đang phát hành → 422 `VERSION_NOT_GREATER` MSG-29; Launcher bắt buộc `signature` BR-45; lưu gói + tính SHA-256 khi tải, gói rỗng / quá `Releases:MaxPackageBytes` → 400; bản đang phát hành → SUPERSEDED; `downloadUrl` = `Releases:PublicBaseUrl` (trống thì theo request) + `/api/v1/downloads/...`), `RollbackAsync` (bản đang phát hành → WITHDRAWN, bản SUPERSEDED liền trước → PUBLISHED; không có → 422 `NO_PREVIOUS_RELEASE`; bản không đang phát hành → `INVALID_STATE`). Audit `RELEASE_PUBLISHED`, `RELEASE_ROLLED_BACK`. `IReleaseStorage` + `LocalReleaseStorage` (`Releases:Root`, mặc định `storage/releases`; ghi file tạm rồi đổi tên; chặn tên lạ / ../). Endpoint `/client-releases` (Admin; POST multipart bỏ giới hạn body riêng route), `/client-releases/{id}/rollback`, `GET /downloads/{app}/{version}/{fileName}` công khai có Range. `ReleaseStatus.Superseded`.
**Quyết định**: chưa dùng MinIO (thêm gói S3 + hạ tầng) — lưu đĩa máy chủ sau interface, đổi sau không phải sửa service.
**Kiểm tra**: `dotnet build` 0 warning; `dotnet test` 260/260 (4 test mới: phát hành + SHA-256 + URL + thay bản cũ, MSG-29, chữ ký Launcher + định dạng phiên bản, rollback + NO_PREVIOUS_RELEASE). curl trên API thật: tải lên 300 KB → PUBLISHED, SHA-256 khớp `sha256sum`; cùng phiên bản → 422; danh sách 9.0.0 PUBLISHED / 1.0.0 SUPERSEDED; Range 1000–1999 → 206; học viên → 403; `/client/version` trả bản mới; rollback → 1.0.0 PUBLISHED, 9.0.0 WITHDRAWN, rollback lần nữa → INVALID_STATE.
**Thay đổi hợp đồng API**: contract.15 (mục "Thay đổi hợp đồng API").
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-16 · BE-02 phần 2b (#87) · Bước kịch bản theo Unity, 19 bài LEARN + 10 bài PRACTICE

**Đã làm**
- Bước của 19 kịch bản lấy lại từ **code Unity** (bản quyết định — Duy 16/11: drawio chỉ để tham khảo): lệnh Editor dựng bài học chính của từng kịch bản (bài có nhánh tiến / lùi, đi / về, lắp / tháo thì gộp các nhánh) và xuất bằng `LessonContentApplier.Export` → 168 bước, `check_key` = mã bước của lớp bài học Unity (Unity ghép nội dung máy chủ theo mã này — S07 khớp 8/8), `highlight_key` từ bài học. Migration `SyncScenarioStepsFromUnity` (chỉ dữ liệu). Mục tiêu / tuyến giữ như phần 2a.
- `Modules/Seed/ContentSeedService`: chạy sau seed demo trong `InitializeDatabaseAsync` (mọi môi trường bật migrate lúc khởi động), bỏ qua bài đã có theo mã. Chủ bài là tài khoản hệ thống `agvs-system` (Training Manager, Inactive, mật khẩu ngẫu nhiên). Tạo qua `IExerciseService` (tạo → nộp → đăng) nên dữ liệu + kiểm tra giống bài soạn trên Web, rồi gắn mã, `purpose`, `is_predefined`.
  - 19 bài LEARN: mã = mã kịch bản, tên "Học: <kịch bản> (<xe>)", 1 stage, mọi bước bắt buộc, trời quang, 120 phút.
  - 10 bài PRACTICE EX01 – EX05 mỗi xe: chuỗi stage, ngày / đêm, thời tiết (mưa to, sương nhẹ / dày, sương giữa stage), sự cố theo bảng README (tham khảo), trigger sự cố = trigger mặc định của kịch bản.
  - Quy tắc chung mỗi stage: COLLISION_CRITICAL (BR-16), COLLISION 20, OVERSPEED 10 theo tốc độ tối đa của mục tiêu kịch bản (đẩy lùi / tiếp cận 5 km/h), STEP_MISSING 10, STEP_ORDER 5; điều kiện: đủ bước đúng thứ tự + dừng gài phanh tay.
**Kiểm tra**: `dotnet build` 0 warning; khởi động API: migrate + "đã tạo 29 bài định sẵn", không cảnh báo; `/client/exercises` học viên: learn 19, predefined 10 bài định sẵn (+ 2 bài thử); Unity (vé học viên) nhận đủ, S-10 hiện 12 bài chạy được.
**Thay đổi hợp đồng API**: không (dữ liệu; `check_key` của bước đổi sang mã bước Unity).
**Ảnh hưởng Agent-Rules**: 01 §8 (bài định sẵn seed lúc chạy, bước theo Unity); 03.

### 2026-11-16 · BE-02 phần 2a (#87) · Mục tiêu + bước của 19 kịch bản

**Đã làm**: `ReferenceData.ScenarioSteps.cs` (sinh từ `docs/exercises/AGVS_Scenarios_19.drawio`): 20 `scenario_objectives` (1 mục tiêu / kịch bản, S10-F4D có 2: ĐI `SVC-T1`, VỀ `SVC-T1-RETURN`) với `routeCode`, `startPointCode`, `targetCode`, dung sai, tốc độ tối đa; 165 `scenario_steps` (chữ bước = tên + mô tả trên trang, `manualReference` = "Căn cứ" cắt 64 ký tự, `checkKey` = `Sxx-<xe>-nn`). HasData + migration `SeedScenarioSteps` (chỉ InsertData). `ReferenceData` thành `partial`.
**Lý do**: trước đây `ScenarioDto.routeCodes` rỗng nên Web W-08 không chọn được tuyến (validator bắt buộc `routeCode`) → không tạo được bài tập nào trên Backend thật.
**Quyết định**: bài không di chuyển (kiểm tra xe, khởi động) dùng tuyến `CHECK-COURSE` + `PARKING-AREA` (bãi tập). `highlightKey` để null (trang drawio chỉ có mô tả, chưa có key mesh). Sửa nội dung bước thì sửa drawio rồi sinh lại file bằng script (không sửa tay từng dòng).
**Kiểm tra**: `dotnet build` 0 warning; migrate trên Postgres dev (165 bước). Web W-08 tạo bài S07-F16D (tuyến PB-01 tự điền, 8 bước bắt buộc) → nộp → Publish; học viên `/client/exercises.predefined` có bài; Unity (vé học viên) mở bài, gửi `/sessions/start`, heartbeat, telemetry, `POST /sessions` → Backend chấm FAILED (chưa đi hết tuyến) 100 điểm.
**Thay đổi hợp đồng API**: không (chỉ dữ liệu).
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-11 · EX (#49) · Trang bài luyện tập EX03-F4D-BangChuyenMua

**Đã làm**: điền trang `EX03-F4D-BangChuyenMua` trong `docs/exercises/AGVS_Exercises_10.drawio`: mục tiêu học tập, quy trình tham chiếu, trạng thái vào bài (như S06-F4D nhưng
đèn cốt và đèn xoay đang tắt), đạt khi ≥ 80/100 và không lỗi Nghiêm trọng, 5 / 12 phút, 5 km/h; stage 1 (S06-F4D-XeHangBangChuyen): ngày, Mưa to cả stage; bước khác kịch bản gốc;
BRAKE_FAILURE chèn khi còn cách ô dừng khoảng 10 m, 7 bước xử lý (phanh tay và phanh động cơ, đèn khẩn nguy, N, báo cáo, chờ phanh hoạt động lại); bảng 20 lỗi (14 lỗi của S06, nâng lỗi đèn,
thêm 6 lỗi sự cố) kèm `rule_key`. Điểm cần chốt mục D5 trong `docs/exercises/ra-soat/diem-can-chot-F4D-Hoang.md`.
**Quyết định**: trigger theo vị trí thay cho mặc định TIME 60 giây của seed để sự cố luôn rơi lúc đang tiếp cận (SRS Table 27); sau khi báo cáo, client báo phanh hoạt động lại sau 20 giây
để vẫn chấm được điều kiện dừng 10–15 cm (giả định, chờ GVHD chọn, E3-1); lỗi đèn nâng lên Nặng 10 vì mưa là bối cảnh của bài.
**Kiểm tra**: chỉ tài liệu; so từng trang: chỉ trang EX03-F4D đổi, 10 trang giữ thứ tự và tên; XML đọc được; đo chữ từng ô trong trình duyệt: không ô nội dung nào tràn.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-11 · ST-R2 (#83) · Bước chi tiết 20 case cam kết WF-04 (Cao Thành Duy)

**Đã làm**: Report 5 Test Report thêm sheet **Committed Cases** (định dạng như sheet Workflows, một dòng ở Test Cases cho mỗi nhóm): 20 case Duy cam kết ở BM04 §7.1 —
TC-F02-01..03 (nối cần, góc càng mũi, dừng đúng vạch PB-01), TC-F04-01..03 (tìm hiểu xe F4D / F16D, Xem hoạt động), TC-F06-01..03 (điểm trừ theo quy tắc, điều kiện đạt, enrollment giữ điểm cao nhất / trễ hạn),
TC-F11-01..03 (khoá tài khoản, vai trò theo client, đổi mật khẩu lần đầu), TC-WF04-E2E (DS-04a + DS-04b), TC-ST-10..15, TC-NFR-26. Mỗi case có bước, kết quả mong đợi, điều kiện trước, case Report 5 liên kết
(DT-, ES-, LS-, AR-, ST-, NF-, WF-07/08) và test tự động đang có (xUnit Backend trong CI; Unity Test Runner chạy máy dev). Test Documentation 4.x ghi sheet mới. `docs/reports/Report05_Test_v7.0.pdf` + text xuất lại (101 trang).
**Quyết định**: theo bản cam kết đã ký (BM04 §7.1: F-02, F-04, F-06, F-11), không theo danh sách trong #83 (F-01 thuộc thành viên khác). Sheet riêng thay vì sửa dòng cũ để giữ mã cam kết; không đếm lại trong
Test Statistics (trùng case đã đếm). 13 / 20 case tự động trong CI (Backend), 6 case Unity tự động nhưng chưa chạy trong CI (G-05, cam kết ghi 18), 1 case thủ công (E2E). Mức độ lỗi lấy từ quy tắc TOW_ANGLE của stage
(tác giả EX06-F16D phải đặt CRITICAL cho DS-04b); stage không có quy tắc đó mới dùng score_rules (không critical) và giữ mức client gửi — sửa ghi chú TC-F02-02 ngày 11/11.
**Kiểm tra**: chỉ tài liệu; mở lại workbook (xlsx đọc được, 26 sheet), xem PDF sheet mới đủ 20 case, không tràn ô.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-10 · SC (#58) · Chốt mức Nghiêm trọng 20 trên các trang F4D của Hoàng

**Đã làm**: đổi điểm trừ mức Nghiêm trọng từ 25 thành 20 trên các trang `S01-F4D-KiemTraXe`, `S02-F4D-KhoiDong`, `S04-F4D-DungDoTatMay`, `S06-F4D-XeHangBangChuyen`,
`S07-F4D-RoMoocGPU` (`AGVS_Scenarios_19.drawio`) và `EX04-F4D-GPUDemSuongMu` (`AGVS_Exercises_10.drawio`): 17 ô điểm trừ và 6 ghi chú; cập nhật điểm cần chốt B1, S7-1, E4-7.
**Quyết định** (Hoàng chốt 10/11): Nhẹ 5 / Nặng 10 / Nghiêm trọng 20, khớp mặc định seed BE-02 và StepEngine Unity. Va chạm tàu bay / người vẫn là `COLLISION_CRITICAL` 100 (BR-16).
**Kiểm tra**: chỉ tài liệu; XML đọc được; chỉ 6 trang trên đổi; 20 nằm trong khoảng min–max của từng `rule_key` trong seed.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-10 · BE-10 (#95) · Kết quả học viên, chi tiết phiên, lịch sử, đang tập, dashboard

**Đã làm**: 9 endpoint: `GET /me/history` (học viên, S-07: bài học đã học gom theo kịch bản, luyện tập đã làm, bài giao, 200 phiên gần nhất); `GET /sessions/{id}` và
`/sessions/{id}/track` (CLIENT_ACCESS: chủ phiên, giảng viên của lớp, Training Manager — BR-11; vi phạm kèm điểm trừ Backend tính và lời nhắc của quy tắc, đường đi lấy 1 mẫu mỗi N mẫu);
`PUT /sessions/{id}/comment` (giảng viên của lớp / TM, tối đa 1000 ký tự, chuỗi trống xoá nhận xét); `GET /sessions/in-progress` (phiên IN_PROGRESS của học viên kèm giai đoạn hiện tại,
kịch bản, heartbeat cuối); `GET /results` (W-12: mỗi dòng = học viên × bài giao, chỉ enrollment ASSIGNED, bỏ bài giao huỷ; lọc lớp, học viên, bài, trạng thái, khoảng thời gian theo lần làm
gần nhất; sắp xếp nhiều trường; 3 lỗi hay gặp mỗi dòng), `/results/summary` (số học viên, trung bình điểm cao nhất, tỉ lệ đạt theo bài, 5 lỗi hay gặp), `/results/export` (CSV hoặc PDF A4 ngang
đúng các dòng đã lọc, tối đa 10.000 dòng → 422 `EXPORT_TOO_LARGE`, audit `RESULTS_EXPORTED`); `GET /dashboard` (PORTAL_ACCESS: Admin số tài khoản + bản Simulator mới nhất; Training Manager hàng chờ
duyệt, bài nháp / bị trả lại của mình, lớp, bài giao mở, đang tập, 10 phiên gần nhất; giảng viên theo lớp mình). Heartbeat lưu `current_stage` (migration `AddSessionCurrentStage`).
**Quyết định**: test viết trước và commit trước code. Kết quả, đang tập và dashboard chỉ tính phiên của học viên (phiên trình diễn / chạy thử của giảng viên không vào). Học viên ở hai lớp cùng được giao
một bài chỉ đếm lỗi một lần ở ô tóm tắt. PDF dùng PDFsharp (MIT) với font Be Vietnam Pro nhúng vì server Linux không có font tiếng Việt; ghim `System.Security.Cryptography.Pkcs` 10.0.15 (PDFsharp kéo bản
có lỗ hổng). CSV của nhật ký và kết quả dùng chung `Common/CsvText`. Giai đoạn hiện tại lưu ở cột mới `current_stage` (ngoài ERD) thay vì cache, vì phiên có thể do job khác đọc.
**Kiểm tra**: build 0 warning · test 254/254 (32 mới: kết quả, chi tiết, nhận xét, đường đi, lịch sử, đang tập, dashboard, heartbeat lưu giai đoạn) · format sạch · gọi thử với Postgres (thêm tạm 1 bước cho S07-F16D
rồi xoá): giảng viên tạo bài → TM duyệt → giao lớp K18-01 → học viên nộp 1 phiên (quá tốc 7,2 km/h → 90 PASSED) và mở 1 phiên đang tập; in-progress 1 dòng giai đoạn 1; results 1 dòng PASSED 90 lỗi OVERSPEED;
summary 1 học viên, TB 90, tỉ lệ đạt 1; chi tiết phiên có penalty 10, feedback "Quá 5 km/h khi đẩy"; track everyNth=3 trả 4/10 mẫu, everyNth=0 400; nhận xét: học viên 403, giảng viên 200 (đã trim), quá dài 400;
Admin xem phiên 403, học viên xem dashboard / results 403; sort lạ, outcome lạ, to < from, thiếu format 400; CSV có BOM, PDF hiện đúng tiếng Việt; audit 2 dòng RESULTS_EXPORTED. Đã xoá dữ liệu thử.
**Thay đổi hợp đồng API**: có — contract.14 (README).
**Ảnh hưởng Agent-Rules**: 01 §2 (PDFsharp), §8 (kết quả); 03.
**Gợi ý cho người làm tiếp**: WEB-10 (W-02, W-12, W-13) và Unity S-06, S-07 dùng được; ERD v7.0 cần thêm cột `current_stage`.

### 2026-11-10 · SC (#61, #68, #71, #75, #76) + EX (#54, #55, #56) · Phần của Duy: 5 kịch bản và 3 bài luyện tập

**Đã làm**: điền 5 trang trong `docs/exercises/AGVS_Scenarios_19.drawio`: `S03-F4D-TienLuiLai` (9 bước, 14 lỗi), `S10-F4D-KeoDuongCongVu` (7 bước, 15 lỗi),
`S03-F16D-TienLuiCheDoLai` (10 bước, 15 lỗi), `S07-F16D-PushbackA320` (8 bước, 16 lỗi), `S08-F16D-KeoTienA320` (8 bước, 17 lỗi); và 3 trang trong
`AGVS_Exercises_10.drawio`: `EX03-F16D-PushbackHoanChinh` (5 stage, sự cố SHEAR_PIN_SHEARED), `EX04-F16D-PushbackDem` (2 stage, đêm, HEADSET_LOST),
`EX05-F16D-KeoTienSuongMu` (2 stage, sương mù dày, OBSTACLE). Mỗi lỗi có mức, điểm và mã `score_rules` như trang của Hoàng; trích giáo trình theo M-095 §5.1, §3.2 – 3.4
và M-096 §2.5.2 – 2.5.5, §8.1, §8.5, §8.6, §9.3 (A gãy chốt, C hướng đẩy bị giới hạn, F hỏng thông thoại). Ghi chú rà soát: `docs/exercises/ra-soat/diem-can-chot-F16D-Duy.md`.
**Quyết định**: ghép 8 trang vào một PR vì bài tập đọc lại bảng lỗi của kịch bản; đầu ra có từ mô hình Unity U-04 (cần kéo, hai ngưỡng góc càng mũi, tuyến PB-01).
Khớp trạng thái đầu / cuối giữa S02-F4D → S03-F4D → S04-F4D (luật L7) và S09-F4D → S10-F4D → S05/S07-F4D. Sửa mục giáo trình của S07-F16D từ §8.4 thành §8.5 trên trang
(seed vẫn ghi 8.4, xem điểm cần chốt A1). Bảng lỗi stage 3, 5 của EX03 là bản tạm chờ S09-F16D (#77) và S04-F16D (#72) của Lanh.
**Kiểm tra**: chỉ tài liệu; so từng trang với `develop`: chỉ 8 trang trên đổi, 19 và 10 trang giữ thứ tự và tên; XML đúng; id ô không trùng; đo chữ từng ô trong trình duyệt: không ô nào tràn.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.
**Gợi ý cho người làm tiếp**: seed bước và 29 bài (#87) dùng 8 trang này; cần thêm tuyến `TW-01` vào bản đồ TSN và rút cầu hành khách stand 20 (điểm cần chốt C2, C3).

### 2026-11-10 · 1.6 · Refresh không có token trả 401 thay vì 400

**Đã làm**: `AuthService.RefreshAsync` coi token rỗng (Portal tải trang khi chưa đăng nhập, không có cookie `agvs_rt`) là
`AUTH_REFRESH_INVALID` 401, không qua validator nữa (trước đó trả 400 `VALIDATION_FAILED`). Phát hiện khi thử Web PR #34 (WEB-01) với
Backend thật: mỗi lần mở trang khi đã đăng xuất, console trình duyệt có một lỗi 400.
**Quyết định**: kiểm tra ở BLL, không ở endpoint (endpoint không chứa nghiệp vụ). Token quá 256 ký tự vẫn 400 như cũ.
**Kiểm tra**: build 0 warning · test 224/224 (2 mới, sau khi rebase lên develop 6c132c6) · format sạch · gọi thử với Postgres: không token
401, token sai 401, cookie hợp lệ 200.
**Thay đổi hợp đồng API**: không — `openapi.yaml` vốn chỉ có 200 / 401 cho `/auth/refresh`, nay code khớp.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-10 · BE-09 (2.19, #94) · API nội dung và bài tập cho Unity

**Đã làm**: `GET /client/content` (CLIENT_ACCESS = mọi vai trò trừ Admin): xe ACTIVE kèm bộ phận, bản đồ, giáo trình, kịch bản ACTIVE của xe ACTIVE (mục tiêu, bước, sự cố cho phép,
vùng tốc độ), preset thời tiết ACTIVE, quy tắc chấm, giới hạn tốc độ, danh mục sự cố; `contentVersion` = hash SHA-256 của nội dung (không gồm `generatedAt`) nên chỉ đổi khi dữ liệu đổi,
`ETag` = `"<contentVersion>"`, `If-None-Match` khớp (mã trần, có ngoặc kép, `W/"…"`, danh sách, `*`) → 304. `GET /client/exercises`: `learn` (bài học PUBLISHED, mọi vai trò);
học viên: `predefined` (bài PUBLISHED mới nhất không phải bài học: 10 bài định sẵn + thư viện luyện tập, UC-49) và `assigned` (bài giao OPEN của lớp mình, đúng phiên bản đã giao, kèm lớp, hạn,
trạng thái — BR-11); giảng viên và Training Manager: `demo` (mọi bài READY / PUBLISHED hiện hành) và `testRun` (phiên bản mới nhất DRAFT / RETURNED / READY của chính mình — BR-30).
Mỗi bài kèm phiên bản đầy đủ (giai đoạn, quy tắc, điều kiện hoàn thành) và kết quả tốt nhất theo loại enrollment. Bài dùng kịch bản của xe ngừng dùng bị ẩn. Chỉ dùng danh sách, không dùng map (JsonUtility).
**Quyết định**: tái dùng `CatalogService`, `SettingsService`, `AssignmentService.ListForTraineeAsync` và bộ ánh xạ `ExerciseService.ToVersionDto` thay vì viết truy vấn mới; gói tính lại mỗi request
(hai xe, 19 kịch bản, ~27 KB; chỉ gọi lúc Unity khởi động), chưa cần cache. Thêm `COMPLETED` vào `EnrollmentStatus` của hợp đồng vì lượt học hoàn thành đặt enrollment LEARN ở trạng thái này.
**Kiểm tra**: build 0 warning · `dotnet format` đầy đủ sạch · test 222/222 (17 mới, ES-01) · gọi thử với Postgres: Admin 403 / không token 401, gói 2 xe, 19 kịch bản, 5 preset, 15 quy tắc, 7 sự cố;
If-None-Match 4 dạng đúng (304, 304, 304, 200); đổi tên xe thì mã đổi và mã cũ không còn 304; học viên thấy đúng học / luyện tập / bài giao, giảng viên và Training Manager thấy đúng demo / chạy thử,
huỷ bài giao thì biến mất khỏi học viên; 2 đường dẫn mới trong `/openapi/v1.json`. Đã xoá dữ liệu thử.
**Thay đổi hợp đồng API**: có — contract.13 (README).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: U-01 (Duy), U-10, U-11 (Hoàng) gọi được API thật; dữ liệu bước và bộ phận của kịch bản còn trống tới khi seed BE-02 phần 2 (chờ đặc tả nhóm); BE-10 (kết quả) tiếp theo.

### 2026-11-09 · SC (#65) · Trang kịch bản S07-F4D-RoMoocGPU

**Đã làm**: điền trang `S07-F4D-RoMoocGPU` trong `docs/exercises/AGVS_Scenarios_19.drawio`: vị trí bắt đầu phía sau tàu bay, kéo 1 moóc GPU,
A320 đặt sẵn (đèn chống va chạm nháy 20 giây đầu rồi tắt), người hướng dẫn; 7 bước có tô sáng và trích M-095 §5.1 n), §5.2.4, ch.7;
đèn báo / đồng hồ; điều kiện hoàn thành (GPU trong ô, N, phanh tay, khớp S09-F4D chế độ THÁO); 4 phút; bảng 16 lỗi kèm `rule_key`.
**Quyết định**: đèn chống va chạm cố định "sáng rồi tắt" (thực thể không cấu hình được, contract.7) để bài nào cũng tập bước chờ và khớp
EX04-F4D; dung sai ô GPU 0,5 / 1 m, 10° / 15° là giá trị thử nghiệm; dựng càng GPU để ở S09-F4D THÁO.
**Kiểm tra**: chỉ tài liệu; so từng trang: chỉ trang S07-F4D đổi, 19 trang giữ thứ tự và tên.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · EX (#50) · Trang bài luyện tập EX04-F4D-GPUDemSuongMu

**Đã làm**: điền trang `EX04-F4D-GPUDemSuongMu` trong `docs/exercises/AGVS_Exercises_10.drawio`: mục tiêu học tập, quy trình tham chiếu,
trạng thái vào bài (như S07-F4D nhưng đèn cốt và đèn xoay đang tắt), đạt khi ≥ 80/100 và không lỗi Nghiêm trọng, 5 / 12 phút, 5 km/h;
stage 1 (S07-F4D-RoMoocGPU): đêm, trời quang đổi sang Sương mù dày khi qua vạch đỏ; bước khác kịch bản gốc; GROUND_CONTROL_STOP chèn ở
đầu cánh, 6 bước xử lý; bảng 21 lỗi (16 lỗi của S07, tách lỗi đèn, thêm 4 lỗi sự cố) kèm `rule_key`.
**Quyết định**: trigger sự cố theo vị trí (đầu cánh) thay cho mặc định TIME 60 giây của seed để sự cố luôn rơi lúc xe đang chạy trong
sương mù; bắt bật đèn từ đầu bài vì là ban đêm (M-095 ch.7 lưu ý 1); đi tiếp khi chưa có lệnh = Nghiêm trọng; lệnh tiếp tục sau 20 giây
(giá trị thử nghiệm).
**Kiểm tra**: chỉ tài liệu; so từng trang: chỉ trang EX04-F4D đổi, 10 trang giữ thứ tự và tên; XML đọc được.
### 2026-11-09 · SC (#58) · Ghi chú rà soát kịch bản F4D của Hoàng

**Đã làm**: `docs/exercises/ra-soat/`: README, bản rà soát trang S01-F4D (#59) và danh sách điểm cần chốt sau khi điền S01, S02, S04,
S06, S07-F4D (PR #103 – #106, #108): CI `develop` đỏ ở `dotnet format`, file drawio một dòng gây xung đột, điểm trừ 25 / 20 lệch seed BE-02, lỗi chưa có
`rule_key`, chọn hư hỏng gài sẵn cho stage, câu hỏi cho học viện (đèn xông F4D, đèn khi bật khoá, mốc đo 10–15 cm…).
**Quyết định**: để ghi chú trong repo cạnh file drawio để cả nhóm đọc khi duyệt PR và khi seed bước (#87).
**Kiểm tra**: chỉ tài liệu.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · SC (#64) · Điền kịch bản S06-F4D-XeHangBangChuyen

**Đã làm**: trang `S06-F4D-XeHangBangChuyen` trong `docs/exercises/AGVS_Scenarios_19.drawio`: vị trí (điểm chờ ngoài vạch đỏ vị trí đỗ A320),
xe kéo 1 moóc HH-HL có hàng, thực thể đặt sẵn (A320 sẵn sàng, xe băng chuyền ổn định sau ~20 giây, nhân viên xi-nhan, 2 nhân viên bốc xếp),
9 bước theo M-095 §5.1 n) và bảng kéo Mooc HH-HL §5.2.2 (chờ băng chuyền ổn định, chèn chóp, tín hiệu, ≤ 5 km/h, hướng song song thân tàu bay,
dừng 10–15 cm, sẵn sàng, rời đi ≤ 5 km/h), đèn báo, điều kiện hoàn thành, 14 lỗi có mức độ, điểm trừ và `rule_key`, cách xử lý BRAKE_FAILURE,
OBSTACLE khi làm stage (EX03-F4D).
**Quyết định**: khoảng 10–15 cm đo từ cửa moóc tới đầu băng chuyền; dừng trong 3 giây theo SRS 3.12.11; dưới 10 cm là Nặng, chạm là Nghiêm trọng.
**Kiểm tra**: chỉ tài liệu; so từng trang với `develop`: chỉ trang S06-F4D đổi; ước lượng chữ không tràn ô.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · SC (#62) · Điền kịch bản S04-F4D-DungDoTatMay

**Đã làm**: trang `S04-F4D-DungDoTatMay` trong `docs/exercises/AGVS_Scenarios_19.drawio`: vị trí (làn vào bãi, cách ô ~20 m), trạng thái
bắt đầu khớp kết thúc của S02-F4D, 2 thiết bị đỗ sẵn hai bên, 8 bước theo M-095 §3.2 (vào số, nhả phanh tay) và §3.4 (phanh chân, về N,
cài phanh tay, tắt máy) cộng đặt chèn khi rời xe (§5.2.2), đèn báo theo số §2.4, điều kiện hoàn thành, 11 lỗi có mức độ, điểm trừ và
`rule_key`, cách xử lý sự cố BRAKE_FAILURE khi làm stage.
**Quyết định**: tiến thẳng vào ô (lùi dolly là S08); 5 km/h trong bãi, tắt đèn và rút chìa là giá trị / đề xuất của nhóm.
**Kiểm tra**: chỉ tài liệu; so từng trang với `develop`: chỉ trang S04-F4D đổi; ước lượng chữ không tràn ô.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · SC (#60) · Điền kịch bản S02-F4D-KhoiDong

**Đã làm**: trang `S02-F4D-KhoiDong` trong `docs/exercises/AGVS_Scenarios_19.drawio`: vị trí và trạng thái bắt đầu khớp kết thúc của
S01-F4D, tiên quyết S01 (L4, BR-13), 9 bước theo M-095 §3.1 (số N, phanh tay, khoá ¼ vòng, chờ đèn xông, START ≤ 30 giây, chờ 20 giây
khi thử lại, đọc đèn báo và đồng hồ) cộng thu chèn trước khi nổ máy và kiểm tra khi máy nổ (§4.3 gạch 4, §4.4), đèn báo theo số §2.4,
điều kiện hoàn thành khớp bắt đầu của S03-F4D (L7), 10 lỗi có mức độ, điểm trừ và `rule_key`, cách xử lý sự cố WARNING_LIGHT khi làm stage.
**Quyết định**: thu chèn bánh trước khi nổ máy vì ch.7 cấm rời vị trí điều khiển khi động cơ đang hoạt động. Đèn xông của F4D không có
trong §2.4, mô phỏng hiện trên màn hình (15) là giả định chờ học viện xác nhận. Điểm trừ Nhẹ 5 / Nặng 10 / Nghiêm trọng 25 như các trang khác.
**Kiểm tra**: chỉ tài liệu; so từng trang với `develop`: chỉ trang S02-F4D đổi; ước lượng chữ không tràn ô.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-10 · CI · Sửa CI đỏ do thứ tự using, hook kiểm tra giống CI

**Đã làm**: CI (`.github/workflows/ci.yml`) chạy `dotnet format AGVS.slnx --verify-no-changes` đầy đủ nên đỏ từ BE-03 (#98) tới G-04 (#112) vì thứ tự `using` sai
ở `Program.cs`, `BllServiceCollection.cs`, `AuthServiceTests.cs` — còn hook và quy tắc của nhóm chỉ kiểm tra `whitespace` nên không bắt được. Sửa 3 file bằng `dotnet format AGVS.slnx`;
hook `pre-commit` đổi sang đúng lệnh của CI; Agent-Rules 01 §3, §5, §10 ghi lệnh đầy đủ và yêu cầu CI xanh trên PR.
**Quyết định**: kiểm tra lệnh giống hệt CI ở máy dev để lỗi không lọt lên GitHub. Từ nay xem CI của PR trước khi merge.
**Kiểm tra**: `dotnet format AGVS.slnx --verify-no-changes` sạch · `dotnet build -c Release -warnaserror` 0 warning · test 205/205.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §3, §5, §10; hook pre-commit; 03.

### 2026-11-10 · G-04 (#41, test trước #82) · WF-03, WF-04: phiên tập, chấm điểm, enrollment

**Đã làm**: `POST /sessions/start` (201, gửi lại cùng sessionId trả 200), `POST /sessions/{id}/heartbeat`, `POST /sessions/{id}/telemetry`, `POST /sessions`
(CLIENT_ACCESS = `Policies.Client`: mọi vai trò trừ Admin). **Chấm điểm trên server** (`SessionScorer`, hàm thuần — BR-17, BR-29, NFR-26): điểm stage =
100 − điểm trừ theo quy tắc của stage (tối thiểu 0), điểm bài = trung bình các stage làm tròn; PASSED khi mọi điều kiện hoàn thành của mọi stage đạt, điểm ≥ ngưỡng
của phiên bản bài và không có lỗi CRITICAL, ngược lại FAILED; LEFT / LOGGED_OUT → ABORTED 0 điểm; lượt học = 100 − điểm trừ mặc định của score_rules, COMPLETED.
Điểm tạm, điểm trừ và mức độ client gửi chỉ để đối chiếu: Backend dùng quy tắc của stage (chỉ số `ruleIndex` đúng loại lỗi thì tin, lệch thì tìm quy tắc cùng loại,
không có thì lấy mặc định score_rules; loại lỗi lạ → 422 `SESSION_REJECTED`). Nộp phiên một transaction (phiên + giai đoạn + bước + vi phạm + enrollment, BR-18a); gửi lại
cùng sessionId trả 200 kết quả cũ, không nhân đôi (NFR-11); phiên bất biến (BR-18). Enrollment (BR-27): đếm lượt, giữ điểm cao nhất, NOT_STARTED → PASSED / NOT_PASSED,
NOT_PASSED → PASSED, PASSED không bị hạ, quá hạn vẫn nhận và đánh dấu trễ. Quyền theo loại phiên: PRACTICE chỉ học viên + bản PUBLISHED; ASSIGNED cần assignmentId, thành viên
lớp, đúng phiên bản, bài giao còn mở; DEMO chỉ giảng viên / TM với bài READY/PUBLISHED; TEST_RUN chỉ bài của mình (TM: mọi bài); LEARN chỉ với bài học (purpose LEARN).
Telemetry lưu theo (sessionId, sequence), đến trước hoặc sau bản ghi cuối. Job `StaleSessionJob` (mỗi phút) đóng ABORTED 0 điểm phiên IN_PROGRESS mất heartbeat > 10 phút
(BR-41); bản ghi nộp sau thay kết quả đó và không tính lượt hai lần. `UnitOfWork` dịch vi phạm khoá duy nhất thành `UniqueViolationException` (hai yêu cầu cùng sessionId đồng thời).
**Quyết định**: test viết trước và commit trước code (#82). Bước kịch bản không có trong dữ liệu (client dùng nội dung cũ) bị bỏ qua, không từ chối cả bản ghi. Bài thiếu stage trong
bản ghi (hết giờ, lỗi nghiêm trọng) tính FAILED vì điều kiện hoàn thành của stage đó chưa đạt. Thêm `StepState.Explained` (cột chữ, không cần migration). Hợp đồng giữ nguyên
(contract.12): `mistakeType` của bản ghi là rule_key dạng chuỗi.
**Kiểm tra**: build 0 warning · test 205/205 (34 mới: SES-01..03, TC-ST-09..15, TC-F06-01..03, NFR-11, NFR-26) · format sạch · gọi thử với Postgres: Admin 403, Instructor luyện tập 403,
start 201 / gửi lại 200, heartbeat 204 / phiên lạ 404 / stage 0 400, telemetry 204 ×3 chỉ lưu 2 lô, id lệch 400, nộp 1 lỗi quá tốc → 90 PASSED, gửi lại 200 cùng kết quả (1 phiên, 1 giai đoạn,
2 bước, 1 vi phạm), điểm giả (khai 100, MINOR) → server tính 0 FAILED và lưu mức Critical, LEFT → ABORTED 0, loại lỗi lạ 422, thời gian ngược 422, thiếu stage 400, lượt học 90 COMPLETED,
bài giao thiếu assignmentId 400 / start 201 / nộp PASSED, enrollment ASSIGNED dùng lại dòng tạo lúc giao bài, job đóng phiên mất heartbeat → ABORTED HEARTBEAT_LOST, heartbeat sau đó 409,
bản ghi nộp sau → PASSED 90 (không tính lượt hai lần); 4 đường dẫn trong `/openapi/v1.json`. Đã xoá dữ liệu thử.
**Thay đổi hợp đồng API**: không (làm theo contract.12).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: Unity (U-xx) gọi các API này; BE-10 (kết quả, W-12 đang tập) đọc `training_sessions`, cần giai đoạn hiện tại từ heartbeat (chưa lưu); BE-09 `/client/exercises`
đọc `IAssignmentService.ListForTraineeAsync`.

### 2026-11-10 · G-03 (#40, test trước #81) · WF-02: lớp, vào lớp bằng mã, giao bài

**Đã làm**: 13 endpoint: `GET/POST /classes`, `GET/PUT /classes/{id}`, `POST /classes/{id}/archive`, `POST /classes/{id}/class-code`,
`GET/POST /classes/{id}/members`, `DELETE /classes/{id}/members/{userId}`, `GET /me/classes`, `POST /me/classes/lookup|join`,
`GET/POST /classes/{id}/assignments`, `PUT /assignments/{id}`, `POST /assignments/{id}/cancel`. Lớp: mã 6 ký tự A-Z0-9 do hệ thống sinh (BR-40),
tên duy nhất trong các lớp của một giảng viên (409), sinh lại mã thì mã cũ hết hiệu lực, archive ACTIVE → ARCHIVED (không vào lớp được nữa, bài giao
đang mở vẫn mở). Instructor chỉ quản lý lớp của mình, Training Manager quản lý mọi lớp (BR-12). Thêm thành viên tối đa 500 tên, báo từng tên bị bỏ
qua kèm lý do (không tồn tại, không phải TRAINEE ACTIVE, đã là thành viên, lặp — MSG-32). Học viên vào bằng mã không phân biệt hoa thường; mã sai /
lớp đóng / lớp đã archive cùng `CLASS_CODE_INVALID` (MSG-77), đã là thành viên `ALREADY_MEMBER` (MSG-78). Giao bài chỉ với phiên bản READY hoặc
PUBLISHED hiện hành (`EXERCISE_NOT_READY`, MSG-55; bản nháp mới hơn không bị giao — BR-20), lớp rỗng `CLASS_EMPTY`, hạn nộp phải ở tương lai (MSG-31),
tạo đúng một enrollment ASSIGNED cho mỗi học viên, kể cả người vào lớp sau (BR-25); giao lại bài đã huỷ thì mở lại chính dòng cũ. Huỷ bài giao
OPEN → CANCELLED: ẩn với học viên, giữ enrollment và phiên đã ghi. `IAssignmentService.ListForTraineeAsync` trả danh sách bài giao đang mở của học viên
(nguồn cho `/client/exercises` ở BE-09). Audit CLASS_SAVED, CLASS_JOINED, EXERCISE_ASSIGNED, ASSIGNMENT_CANCELLED.
**Quyết định**: test viết trước và commit trước code (#81). Khoá duy nhất `class_exercises(class, version)` và `exercise_enrollments(user, version, type)` nên
giao lại mở lại dòng cũ và enrollment dùng chung giữa các lớp cùng bài. Mã lớp bỏ 0, O, 1, I cho dễ đọc. `class_code` duy nhất toàn bảng nên mã của lớp
đã archive không bị tái sử dụng. Retire bài đóng bài giao (`CLOSED`, đã có từ G-02) — thêm `CLOSED` vào hợp đồng.
**Kiểm tra**: build 0 warning · test 171/171 (43 mới: CLS-01..03, TC-ST-07, TC-ST-08, TC-F09-01..03) · format sạch · gọi thử với Postgres: trainee tạo lớp 403,
trùng tên 409, thêm thành viên 1 hợp lệ + 3 bỏ qua, giao bài nháp 422, hạn quá khứ 400, giao bài READY 201 (1 enrollment), giao lại 409, vào lớp bằng mã chữ thường
200 / vào lại 422 / mã lạ 422, đổi hạn, huỷ 200 và huỷ lại 422 (enrollment còn nguyên), giao lại sau huỷ mở lại cùng dòng, archive rồi vào bằng mã 422, retire bài
→ bài giao CLOSED, audit đủ 4 loại; 12 đường dẫn trong `/openapi/v1.json`. Đã xoá dữ liệu thử.
**Thay đổi hợp đồng API**: có — contract.12 (README).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: WEB-08 (W-10, W-11, P-11, P-12) và LCH P-15 dùng được; BE-09 `/client/exercises` đọc từ `ListForTraineeAsync`.

### 2026-11-10 · BE-04 (1.5, #89) · Nhật ký kiểm tra: xem và xuất CSV

**Đã làm**: `GET /audit-logs` (Admin, AUDIT_VIEW): lọc người, hành động, loại đối tượng, khoảng thời gian; mặc định 7 ngày gần nhất, tối đa 12 tháng
(MSG-07), kết thúc phải sau bắt đầu (MSG-31), 50 dòng / trang (tối đa 200), mới nhất trước, trả username, vai trò và detail dạng object.
`GET /audit-logs/export`: CSV đúng các dòng đã lọc, cùng thứ tự; UTF-8 có BOM cho Excel, chặn công thức Excel (ô bắt đầu = + - @), tối đa 50.000
dòng (422 `EXPORT_TOO_LARGE`). Chỉ đọc, không có sửa / xoá. `AuthService` ghi thêm LOGIN, LOGOUT, PASSWORD_CHANGED cùng transaction (trước đó
chỉ ghi log) — đủ cho NFR-23. `AuditScrubber` trong `AuditTrail.Record` xoá mọi thuộc tính tên chứa password / token / secret / hash / signature
khỏi detail, kể cả lồng nhau (lưới an toàn BR-05).
**Quyết định**: đăng nhập sai không ghi audit (bản ghi cần người thực hiện, lỗi đã có log và bộ đếm khoá); danh sách lọc `action` theo hằng
`AuditActions` (lạ → 400). Chưa có việc xoá bản ghi sau 12 tháng — chỉ cam kết "giữ ≥ 12 tháng", chưa có job dọn.
**Kiểm tra**: build 0 warning · test 128/128 (10 mới: RS-11, RS-12, NF-23 + audit đăng nhập) · format sạch · gọi thử với Postgres: Manager và Instructor
403, Admin xem 7 ngày 200, lọc LOGIN + phân trang, kết thúc trước bắt đầu 400, 18 tháng 400, hành động lạ 400, export 200 (BOM, đúng header,
Content-Disposition), không dòng nào trong `audit_logs` chứa chữ password; 2 đường dẫn có trong `/openapi/v1.json`.
**Thay đổi hợp đồng API**: có — contract.11 (README).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: WEB-09 (W-14) dùng được; mọi service mới gọi `IAuditTrail.Record` trước `SaveChanges`.
### 2026-11-09 · SC (#59) · Điền kịch bản S01-F4D-KiemTraXe

**Đã làm**: trang `S01-F4D-KiemTraXe` trong `docs/exercises/AGVS_Scenarios_19.drawio`: vị trí, trạng thái xe, 4 cách gài hư hỏng
(ngẫu nhiên, chỉ loại khắc phục được, một hư hỏng cụ thể cho EX01-F4D, không gài), bảng 9 hư hỏng gài sẵn (bước phát hiện, khắc phục
tại chỗ, kết luận đúng), 9 bước theo M-095 §4.1, §4.3, §4.4 kèm điều khiển tô sáng (có kiểm tra phanh khi máy tắt và ngoài cabin theo §4.4),
đèn báo theo số §2.4 (16–22 là công tắc), điều kiện hoàn thành khớp trạng thái bắt đầu của S02-F4D, 8 lỗi có mức độ, điểm trừ và `rule_key`.
**Quyết định**: mục động cơ của §4.3 để S02, hiệu lực phanh khi xe chạy để S03 (SRS 3.12.2 nêu đủ 8 mục, ghi chú trên trang). Đèn sáng
khi bật khoá mà máy chưa nổ là giả định của nhóm. Điểm trừ Nhẹ 5 / Nặng 10 / Nghiêm trọng 25 như các trang đã điền; seed BE-02 đang để
Nghiêm trọng 20, DEFECT_NOT_REPORTED 20, cần chốt khi seed bước (#87).
**Kiểm tra**: chỉ tài liệu; so từng trang với `develop`: chỉ trang S01-F4D đổi, 19 trang giữ tên và thứ tự; ước lượng chữ không tràn ô.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · G-02 (#39, test trước #80) + BE-08 (#93) · Bài tập: soạn bài và vòng đời phiên bản

**Đã làm**: 13 endpoint: `GET/POST /exercises`, `GET /exercises/{id}`, `PUT /exercises/{id}/draft`, `POST /exercises/{id}/duplicate`,
`GET /exercises/{id}/versions`, `GET /exercise-versions/{id}`, `POST …/validate|submit|review|publish|withdraw|retire`, `GET /exercise-reviews`.
Soạn bài: nhiều stage theo thứ tự, mọi stage cùng xe (422 `STAGES_VEHICLE_MISMATCH`, BR-37); kịch bản ACTIVE; sự cố chỉ trong fault_options
của kịch bản (BR-10); bước bắt buộc phải có trong kịch bản; preset ACTIVE; thời gian, ngưỡng đạt, điểm trừ trong khoảng score_rules và giới
hạn tốc độ ≤ giới hạn cao nhất của kịch bản (422 `OUT_OF_RANGE`, MSG-54/64); va chạm tàu bay luôn CRITICAL (BR-16); tên duy nhất (409).
Lưu nháp: DRAFT ghi đè (cần rowVersion), RETURNED/READY/PUBLISHED tạo phiên bản kế tiếp (BR-20), PENDING 422 `INVALID_STATE`; Instructor chỉ
sửa bài mình (BR-12), bài định sẵn chỉ đọc nhưng nhân bản được (BR-39). Vòng đời theo SDD §6.1: nộp kiểm tra BR-23 (422
`EXERCISE_INCOMPLETE` kèm danh sách, gồm thiếu quy tắc va chạm tàu bay), Training Manager nộp → READY ngay; duyệt / trả lại (lý do ≥ 10 ký
tự, mỗi phiên bản quyết định một lần); publish / withdraw; retire đóng các bài giao đang mở; mọi bước chỉ Training Manager. Audit
EXERCISE_SAVED, SUBMITTED, REVIEWED, PUBLISHED, WITHDRAWN, RETIRED.
**Quyết định**: test viết trước và commit trước code (#80). Danh sách lọc/phân trang ở BLL (vài trăm bài). Bản vừa duyệt thành
`current_version_id`; bản cũ giữ trạng thái cho bài giao cũ. Stage lưu jsonb dạng hợp đồng (trigger, điều kiện hoàn thành, start
condition). Chưa có: chụp lại nội dung kịch bản lúc duyệt (BR-20 snapshot) và thông báo tác giả (BR-34, hiện đọc qua trạng thái) — để ở #93.
**Kiểm tra**: build 0 warning · test 118/118 (29 mới: EXV-01..03, TC-ST-01..06, EM-01..05, TC-F08-01..03) · format sạch · gọi thử với Postgres
(thêm tạm 2 bước cho S07 rồi xoá): admin 403, điểm trừ 40 → 422, tạo EX-0001 201, trùng tên 409, lưu đè nháp 200, duyệt bản nháp 422, nộp →
PENDING, hàng chờ 1, instructor duyệt 403, lý do ngắn 400, duyệt → READY, publish/withdraw/publish, sửa bản PUBLISHED → v2 DRAFT, retire 200,
lịch sử 2 phiên bản, audit đủ 6 loại; 13 đường dẫn trong `/openapi/v1.json`. Đã xoá bài thử.
**Thay đổi hợp đồng API**: có — contract.10 (README).
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: WEB-06/07 (W-07, W-08, W-09, P-10) dùng được; #81/#40 lớp + giao bài dùng `ExerciseVersion.Status` READY/PUBLISHED.

### 2026-11-09 · BE-06 (1.4, #91) · API cấu hình mô phỏng

**Đã làm**: `GET/POST /weather-presets`, `PUT /weather-presets/{id}` (tầm nhìn 50–10.000 m, ma sát 0,30–1,00 MSG-07; tên duy nhất không phân
biệt hoa thường MSG-08; trời quang không có cường độ, mưa/sương bắt buộc; ngừng dùng bị chặn khi phiên bản READY/PUBLISHED dùng — BR-33,
422 `IN_USE`); `GET/PUT /score-rules` (15 loại lỗi + ngưỡng đạt + giới hạn thời gian; 0 ≤ min ≤ mặc định ≤ max ≤ 100, thời gian 1–120;
`COLLISION_CRITICAL` luôn critical BR-16); `GET/PUT /speed-limits` (1–40 km/h kèm nguồn, dung sai quá tốc 1–5 giây, lưu vào
`maps.speed_zones` + dòng `OVERSPEED_TOLERANCE_SEC`; hạ giới hạn thì hạ vùng riêng của kịch bản ACTIVE, vùng bị bỏ thì xoá khỏi kịch bản);
`GET /faults` (7 sự cố, tên + phản ứng mong đợi, xe áp dụng suy từ fault_options của kịch bản). Audit PRESET_SAVED, SCORING_RULE_CHANGED
(chỉ khi có thay đổi), SPEED_LIMIT_CHANGED (kèm kịch bản bị hạ). Sửa `ValidationExtensions`: tên field lồng nhau camelCase từng đoạn
(`limits[0].limitKmh`) — trước đó BE-05 trả `steps[0].Instruction`.
**Quyết định**: `MistakeType` của openapi theo `rule_key` đã seed (khớp StepEngine Unity) — contract.9. Validator con dùng `ChildRules`, không
tách `AbstractValidator` có tham số ctor (AddValidatorsFromAssembly đăng ký vào DI làm API không khởi động được).
**Kiểm tra**: build 0 warning · test 89/89 (16 mới, RS-05..RS-10) · format sạch · gọi thử với Postgres: instructor xem 200 / thêm 403, thêm preset
201, trùng tên 409, ngoài khoảng 400, ngừng dùng 200; quy tắc chấm min > max 400, va chạm tàu bay không critical 400, đổi rồi trả lại 200; giới
hạn 41 km/h + thiếu nguồn 400, lưu lại 200; /faults 7 dòng; audit có dòng; 5 đường dẫn có trong `/openapi/v1.json`. Đã xoá preset thử.
**Thay đổi hợp đồng API**: có — contract.9 (README).
**Ảnh hưởng Agent-Rules**: 01 §2 (FluentValidation); 03.
**Gợi ý cho người làm tiếp**: WEB-05 (W-06) dùng được; BE-08 (soạn bài) kiểm tra quy tắc chấm của stage trong khoảng score_rules (BR-24).

### 2026-11-09 · BE-05 (1.3, #90) · API danh mục xe, bộ phận, kịch bản

**Đã làm**: 12 endpoint: `GET /vehicles` (lọc status), `GET/PUT /vehicles/{id}`, `PUT /vehicles/{id}/status` (MSG-27 `LAST_ACTIVE_VEHICLE`),
`POST/PUT/DELETE /vehicles/{id}/components[/{componentId}]` (highlight key duy nhất trong xe, MSG-08), `GET /syllabi`, `GET /maps`,
`GET /scenarios` (lọc xe, nhóm, status), `GET/PUT /scenarios/{id}` (mô tả, hướng dẫn + trích giáo trình của bước, vùng tốc độ ≤ giới hạn
hệ thống của xe MSG-07, dung sai, sự cố trong danh mục tối đa một lần MSG-08, sự cố đang dùng trong bài READY/PUBLISHED không bỏ được),
`PUT /scenarios/{id}/status` (MSG-66 `IN_USE`). Audit VEHICLE_SAVED (sửa xe, đổi trạng thái, thêm/sửa/xoá bộ phận), SCENARIO_SAVED.
Policy mới `Policies.Portal` (PORTAL_ACCESS: Admin, Training Manager, Instructor) cho các GET; sửa dùng `Policies.Manager`.
**Quyết định**: không có thêm xe / thêm kịch bản, request không nhận mã, loại, asset, thực thể tham gia (BR-09, BR-35). `fault_options` vẫn
lưu dạng seed/Unity `{ code, trigger: { type, value }, maxReactionSec }`, API đổi sang dạng hợp đồng. ERD không có cột vùng tốc độ ở
`scenarios` → vùng tốc độ riêng của kịch bản lưu trong `completion_tolerances.speedZones`; trả về là giới hạn hệ thống của xe (maps) hạ
theo giá trị riêng. `syllabusCode` của xe suy từ kịch bản của xe. Enum `FaultCode` của openapi sửa theo SRS (contract.8).
**Kiểm tra**: build 0 warning · test 73/73 (17 mới, VS-01..VS-08) · format sạch · gọi thử với Postgres: instructor xem xe 200 / sửa 403,
sửa xe 200, rowVersion cũ 409, ngừng F4D rồi F16D 422 LAST_ACTIVE_VEHICLE, bộ phận 201 / trùng key 409 / xoá 204, lọc kịch bản theo xe +
PUSHBACK, nhóm lạ 400, chi tiết S07-F16D (vùng tốc độ, sự cố), vùng 6 km/h 400, sửa hợp lệ 200, sự cố trùng 409, retire/reactivate 200,
admin xem bản đồ + giáo trình 200, audit có dòng; 10 đường dẫn có trong `/openapi/v1.json`.
**Thay đổi hợp đồng API**: có — contract.8 (README).
**Ảnh hưởng Agent-Rules**: 01 §6, §8; 03.
**Gợi ý cho người làm tiếp**: WEB-04 (W-04, W-05, P-08, P-09) dùng được; `GET /faults` và giới hạn tốc độ hệ thống làm ở BE-06.

### 2026-11-09 · BE-02 phần 1 (3.3, #87) · Seed danh mục tham chiếu

**Đã làm**: `ReferenceData` + HasData, migration `SeedReferenceCatalog`: giáo trình VJC-VJAA-M-095 (02/00, 30/10/2023) và M-096
(03/00, 13/03/2026); bản đồ TSN-APRON (10 tuyến, 4 điểm xuất phát, vùng tốc độ BR-14: F4D 20/5, F16D 25/5/5 km/h kèm mục giáo
trình); 5 preset thời tiết; 18 score_rules (15 loại lỗi + PASS_THRESHOLD 80, TIME_LIMIT_MIN 15, OVERSPEED_TOLERANCE_SEC 2);
19 kịch bản S01..S10-F4D, S01..S09-F16D (nhóm, mô tả, mục giáo trình, sự cố cho phép theo SRS Table 26/27). Test
`ReferenceDataTests` giữ dữ liệu nhất quán.
**Quyết định**: điểm trừ mặc định theo diagram mẫu và StepEngine Unity (Nhẹ 5, Nặng 10, Nghiêm trọng 20) vì SRS không ghi số;
va chạm tàu bay/người là COLLISION_CRITICAL (BR-16). Bước kịch bản và bài LEARN/PRACTICE để phần 2, chờ đặc tả của nhóm.
**Kiểm tra**: build 0 warning · test 56/56 · format sạch · migration chạy trên DB cũ và DB trống, đọc lại đủ 19 kịch bản, 2 giáo
trình, 5 preset, 18 quy tắc · API khởi động, /health 200.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.

### 2026-11-09 · BE-03 (1.2, #88) · API người dùng, import Excel, đổi vai trò

**Đã làm**: 9 endpoint `/users` theo contract.6 (Policies.Admin): danh sách lọc/tìm/sắp xếp/phân trang, tạo, xem, sửa (vô hiệu hoá thu hồi
mọi phiên), đổi vai trò (BR-36 thu hồi token), cấp mật khẩu tạm 72 giờ (mở khoá, bắt đổi), mẫu import XLSX/CSV, xem trước import
(header, 5 MB, 2.000 dòng, kiểm tra từng dòng, trùng trong file/CSDL — BR-31), xác nhận tạo TRAINEE kèm mật khẩu khởi tạo.
`IAuditTrail` ghi USER_CREATED, USER_UPDATED, USER_DEACTIVATED, PASSWORD_RESET, ROLE_ASSIGNED, USERS_IMPORTED. Lỗi 422
(`AppErrorKind.BusinessRule`, `LAST_ADMIN` BR-07). Middleware: request không bind được → 400 thay vì 500. Luật mật khẩu theo
BR-05 của SRS v7.0 (≥ 8 ký tự, có chữ và số) dùng chung cho đổi mật khẩu — xong SR-31. Test dùng chung `Fakes/InMemoryStore`.
**Quyết định**: bản xem trước import giữ trong IMemoryCache (một instance API; staging nhiều instance thì chuyển sang bảng/Redis);
kiểm tra trùng lại khi xác nhận; mật khẩu không bao giờ vào audit.
**Kiểm tra**: build 0 warning · test 52/52 (21 mới) · format sạch · gọi thử với Postgres: list + lọc ADMIN/TRAINING_MANAGER/INACTIVE,
tạo 201, trùng 409, đổi vai trò 200, rowVersion cũ 409, vô hiệu hoá 200, admin cuối 422 LAST_ADMIN, mật khẩu tạm 200, mẫu XLSX,
import xem trước 1 hợp lệ / 1 trùng, xác nhận tạo 1, sai header 400, Instructor gọi /users 403, JSON hỏng 400, 5 loại audit có dòng.
**Thay đổi hợp đồng API**: không (làm theo contract.6).
**Ảnh hưởng Agent-Rules**: 01 §2, §6; 03.
**Gợi ý cho người làm tiếp**: Web W-03 (WEB-03) và Launcher login (LCH-01) dùng được API này; chặn API khi mustChangePassword (SR-30)
và kiểm tra hạn mật khẩu tạm lúc đăng nhập (SR-16) chưa làm.

### 2026-11-09 · BE-01 (G-01, #37) · CSDL đủ 28 bảng theo Physical ERD v7.0

**Đã làm**: Entity + cấu hình EF cho syllabi, maps, vehicle_components, scenario_objectives, scenario_steps, weather_presets,
score_rules, exercise_versions, exercise_stages, evaluation_rules, class_members, class_exercises, exercise_enrollments,
training_sessions, session_telemetry, session_stages, session_step_progress, violation_events, audit_logs; làm lại vehicles,
scenarios, exercises; client_releases thêm `published_by`, `release_notes` (text). Check constraint (thời tiết, score_rules,
quy tắc MISTAKE có score_rule), index theo NFR-29 + partial index phiên IN_PROGRESS. Migration `AlignPhysicalErdV7` sửa tay:
xoá 4 kịch bản mẫu và bảng exercises cũ, mặc định jsonb `[]`, `notes text[]` → `release_notes text` (array_to_string),
`published_by` điền bằng Administrator đầu tiên. DevSeed gán người đăng cho bản Launcher mẫu.
**Quyết định**: jsonb là `string` trong C# (đơn giản, service tự đọc); mã kịch bản/bài varchar(32) cho mã mới (lệch ERD có chủ ý,
cần sửa ERD); kịch bản và dữ liệu tham chiếu seed ở BE-02.
**Kiểm tra**: build 0 warning · test 29/29 · format sạch · `has-pending-model-changes` sạch · migration chạy trên DB cũ có dữ liệu
(4 user, 1 release: notes chuyển đúng, published_by có) và DB trống (28 bảng, 4 check constraint, partial index) · gọi thử
`/health` 200, `/launcher/releases/latest` 200 (notes 2 ý), login trainee launcher 200, `/me` 200, `/auth/launch-ticket` 200,
admin vào launcher 403 `AUTH_ROLE_NOT_ALLOWED`.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §8; 03.
**Gợi ý cho người làm tiếp**: BE-02 seed giáo trình, bản đồ, 19 kịch bản, thời tiết, score_rules, 29 bài LEARN/PRACTICE.

### 2026-11-09 · ST-R2 (#83) · Viết đủ test case cho toàn bộ app

**Đã làm**: Report 5 Test Report thêm 205 case hệ thống (16 sheet: mọi chức năng SRS v7.0 còn thiếu, 19 kịch bản học, 10 bài
luyện tập, 4 WF demo, 15 chuyển trạng thái, 30 NFR), tổng 266 case, 212 Pending (chưa test). Unit Test thêm 9 hàm viết trước
cho module sắp code (EXV-01..03, CLS-01..03, SES-01..03), 40 case Untested. Task test: #80 – #82 (test trước), Simulation#134,
#135 (test sau khi code), #83 (vòng 2). `docs/reports/Report05_Test_v7.0.pdf` xuất lại.
**Quyết định**: luật nghiệp vụ Backend viết test trước rồi code; Unity và giao diện code xong mới test; case hệ thống viết trước,
chạy vòng 2 (17–18/11). Case chưa chạy để Pending / Untested, chạy xong điền kết quả.
**Kiểm tra**: chỉ tài liệu, không đổi code chạy.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · SC · Mã kịch bản và bài luyện tập mới trong mọi report

**Đã làm**: SRS (Table 26, 27 và mọi chỗ nhắc kịch bản), SDD, Report 5, Schedule, Project Tracking, Design Brief, BM04 đổi
T-xx / G-xx / EX-Dxx sang `Sxx-F4D-…`, `Sxx-F16D-…`, `EXxx-F4D-…`, `EXxx-F16D-…`; `docs/reports` xuất lại; Agent-Rules 01 §8,
openapi (mô tả và ví dụ `Scenario.code`), README `docs/exercises` (cột "Mã cũ").
**Quyết định**: giữ nguyên Known Gap G-01 – G-07 (là mã lỗ hổng, không phải kịch bản) và phần kết quả AI nguyên văn trong
Self Review 07/11. Hai bài demo do giảng viên tạo trong Design Brief đặt mã EX06-F4D-VanChuyenDolly, EX06-F16D-KeoDayTauBay.
**Kiểm tra**: quét PDF nộp: không còn T-xx, G-xx (ngoài Known Gap), EX-Dxx; build/test không đổi.
**Thay đổi hợp đồng API**: chỉ mô tả và ví dụ của `Scenario.code`, không đổi field.
**Ảnh hưởng Agent-Rules**: 01 §8, 03.

### 2026-11-09 · SC (#58), EX (#46) · Chia lại: 19 kịch bản trước, 10 bài luyện tập sau

**Đã làm**: `docs/exercises/AGVS_Scenarios_19.drawio` (19 trang khung, mỗi trang một kịch bản) và `AGVS_Exercises_10.drawio`
(10 trang khung, mỗi trang một bài và các stage); README viết lại. Issue #59–#77 (kịch bản) và #47–#56 (bài tập, gắn
blocked by kịch bản), chia đều 4 người: Duy 5 + 3, Hoàng 5 + 2, An 5 + 2, Lanh 4 + 3.
**Quyết định** (Duy chốt 09/11): mã kịch bản `Sxx-F4D-…` / `Sxx-F16D-…`, mã bài `EXxx-F4D-…` / `EXxx-F16D-…` (thay T-xx, G-xx,
EX-Dxx trong file nội dung; SRS giữ mã cũ, README có bảng đối chiếu). Bài học = 1 stage = 1 kịch bản; bài luyện tập nhiều stage.
**Kiểm tra**: chỉ tài liệu, không đổi code chạy.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-09 · EX (#46) · Mẫu bài tập định sẵn EX-D01 – EX-D10

**Đã làm**: `docs/exercises/`: diagram mẫu `_mau_F4D_F16D.drawio` (Duy soạn: bài dolly F4D, bài kéo đẩy tàu bay F16D) và
README (các mục bắt buộc của một bài, danh sách 10 bài theo SRS Table 27, phân công, cách nộp). Issue #47–#56 giao cho
Hoàng (D01, D03, D04, D06), An (D02, D05, D07), Lanh (D08, D09, D10).
**Quyết định**: dùng mã EX-D01 – EX-D10 của SRS Table 27; mã trong file mẫu (EX-D06, EX-D12) là nháp. Người làm được tùy
chỉnh bước, lỗi, vị trí nhưng giữ đủ mục và điều kiện hoàn thành chính. Đặc tả này là nguồn cho seed 10 bài PRACTICE (#13).
**Kiểm tra**: chỉ tài liệu, không đổi code chạy.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-07 · 0.5 · Thực thể tham gia đặt sẵn trong kịch bản (contract.7)

**Đã làm**: openapi `1.0.0-contract.7`: bỏ `PUT /scenarios/{scenarioId}/apron-traffic`, bỏ audit `TRAFFIC_SAVED`, `Scenario.apronTraffic` chỉ đọc; tham chiếu SRS 3.5.x đánh số lại.
**Quyết định** (Duy chốt 07/11 sau góp ý review): thực thể tham gia (NPC, tàu bay, xe khác) do đội phát triển đặt sẵn trong kịch bản, kịch bản nào có thì có, không ai chỉnh được. SRS bỏ 3.5.3 Configure Apron Traffic (46 chức năng). Cột `scenarios.apron_traffic` giữ nguyên, chỉ seed.
**Kiểm tra**: redocly lint không thêm lỗi; không đổi code chạy.
**Thay đổi hợp đồng API**: có — contract.7, README.
**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-07 · 0.4 · Tài liệu trong repo khớp baseline v7.0

**Đã làm**: `docs/reports/` (phiếu đăng ký v7.0, Report 1–4 v7.0 dạng PDF + text cho agent đọc); `docs/diagrams/` (Use case
v7.0, ERD v7.0 ba mức, state machine + activity của SDD §5–6 gồm nguồn Mermaid); openapi `1.0.0-contract.6`; Agent-Rules 01 §1, §8.
**Quyết định** (Duy chốt 07/11): bài duyệt xong là READY, Training Manager publish thành PUBLISHED (thư viện luyện tập) hoặc withdraw.
**Kiểm tra**: redocly lint không thêm lỗi so với contract.5; build + test không đổi (không sửa code chạy).
**Thay đổi hợp đồng API**: có — contract.6, README.
**Ảnh hưởng Agent-Rules**: 01 §1, §8; 03.
**Gợi ý cho người làm tiếp**: phần code còn thiếu so với v7.0 đã thành issue trên GitHub (nhãn `review-2-gap`).

### 2026-11-01 · 0.2 · Khớp Physical ERD v2: users, roles, classes, client_releases, row_version

**Đã làm**: `users.status` (enum `UserStatus`, `IsActive` còn là thuộc tính tiện lợi không lưu), bảng `roles` (4 dòng seed, `users.role_id` FK; trong C# vẫn là enum `UserRole`), `row_version` = cột hệ thống `xmin` cho users/vehicles/scenarios/classes; `classes` theo ERD (class_code char(6), description, joining_open, status, instructor_id bắt buộc); `releases` → `client_releases` (+ status, withdrawn_at, signature, published_at); đổi tên cột khoá chính (user_id, class_id, vehicle_id, scenario_id, release_id). Migration `AlignPhysicalErdV2` (có SQL chuyển dữ liệu role/status cũ). Seed lớp demo đổi mã `K18A01` (đúng 6 ký tự A-Z0-9).
**Quyết định**: migration tự sinh bị sửa tay: bỏ cột `xmin` (cột hệ thống Postgres, không tạo được), thêm SQL chuyển `role` (chữ) → `role_id` (uuid) và `is_active` → `status`.
**Kiểm tra**: build 0 warning · test 26/26 · format sạch · `has-pending-model-changes` sạch. **Đã chạy migration trên Postgres 17 (Docker) với DB cũ có dữ liệu: users/role/status/classes/client_releases chuyển đúng; login 4 vai trò, /me, launch-ticket, chặn Admin→Launcher và Trainee→Portal đều đúng.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: 01 §1, §8.
**Còn lệch ERD v2**: `exercises`/`vehicles`/`scenarios` thiếu nhiều cột; `client_releases.published_by`, `release_notes` text; các bảng của module chưa làm (exercise_versions, class_members, training_sessions…).

### 2026-11-01 · 0.2 · Dọn bảng cũ, thêm `users.temp_password_expires_at`

**Đã làm**: xoá entity + bảng `scoring_parameters`, `assignments`, `attempts`, cột `users.class_id`, `exercises.mode`, enum `TrainingMode`; thêm `users.temp_password_expires_at` (Physical ERD v2). Các cột phiên đăng nhập khác (`launcher_session_id`, `launcher_session_started_at`, `refresh_tokens.session_id/session_started_at`, `launch_tickets.session_id/session_started_at`) đã có từ 1.21. Migration `DropLegacyTablesAddTempPassword`.
**Quyết định**: `UserProfile.classCode/className` (đã deprecated trong contract) trả null; chưa kiểm tra hạn mật khẩu tạm — làm cùng endpoint Admin cấp mật khẩu tạm (1.7).
**Kiểm tra**: build 0 warning · test 26/26 · format sạch. Chưa chạy migration trên Postgres thật (máy không có Docker).
**Thay đổi hợp đồng API**: không (field deprecated giữ nguyên, giá trị null).
**Ảnh hưởng Agent-Rules**: 01 §8.
**Còn lệch Physical ERD v2**: `users.status` (code dùng `IsActive`), `users.role_id` + bảng `roles` (code dùng enum), `row_version`, `classes`/`exercises` kiểu cũ.

### 2026-11-01 · 1.6 · Policy phân quyền bỏ Admin khỏi nghiệp vụ

**Đã làm**: `Policies.Manager` chỉ còn TrainingManager; `Policies.Instructor` = TrainingManager + Instructor. Trước đó cả hai cho Admin vào, trái BR-12 / SRS Table 7 (Admin chỉ quản lý tài khoản).
**Quyết định**: chưa endpoint nào dùng Policies.Manager / Instructor nên không đổi hành vi hiện tại; endpoint Admin (quản lý người dùng) dùng `Policies.Admin`.
**Kiểm tra**: build 0 warning · test 26/26.
**Thay đổi hợp đồng API**: không.
**Ảnh hưởng Agent-Rules**: không.

### 2026-10-31 · 0.3 · Launcher tự cập nhật, contract.5, Agent-Rules khớp SRS v6.6

**Đã làm**: openapi `1.0.0-contract.5`; `GET /launcher/update` (công khai, 204 khi chưa có bản ký); cột `releases.signature`,
migration `AddReleaseSignature`; test `ReleaseServiceTests`; sửa mô tả `POST /sessions` theo BR-18a mới.
**Quyết định** (Duy chốt 31/10): Launcher tự cập nhật từ gói ký; `pub_date` giữ tên của tauri-plugin-updater; bản chưa ký coi như
chưa có cập nhật; Conceptual ERD v2 sửa enrollment bắt buộc; bỏ `system_settings`.
**Kiểm tra**: build 0 warning, test BLL; chưa chạy với Postgres vì Docker tắt, endpoint chưa gọi thử.
**Thay đổi hợp đồng API**: có — README.
**Ảnh hưởng Agent-Rules**: 01 §1, §2, §8; 03.
**Gợi ý cho người làm tiếp**: API đăng bản (W-15) làm cùng upload MinIO; bảng thật là `releases`, đổi tên theo Physical ERD ở task sau.

### 2026-10-26 · 0.3 · Agent-Rules khớp SRS v6.5

**Đã làm**: 01 §1 (vai trò Launcher/Unity, nguồn SRS v6.5 + ERD v2 + Physical ERD), §2 (hợp đồng chuẩn
`docs/api/openapi.yaml`), §6, §8 (bảng đích theo ERD, bài tập không lưu xe / thời tiết mặc định, purpose LEARN/PRACTICE/
CUSTOM, mọi phiên có enrollment và được chấm, 19 kịch bản); 03 trạng thái + việc treo (bỏ attempts, 12 kịch bản + thử thách).
**Ảnh hưởng Agent-Rules**: 01 §1, §2, §6, §8; 03.

### 2026-10-25 · 0.3 · Hợp đồng contract.4 — khớp Conceptual ERD v2 (SRS v6.5)

**Đã làm**: `ExerciseVersionInput` bỏ `vehicleId`, `weatherPresetId`; `ExerciseStageInput.startWeatherPresetId` bắt buộc;
`ExercisePurpose` (LEARN · PRACTICE · CUSTOM), `EnrollmentType` thêm LEARN; `StartSessionRequest` / `SessionRecord` bỏ
`scenarioId`, `exerciseVersionId` bắt buộc; `ClientExerciseDelivery.learn`.
**Quyết định** (Duy chốt, giữ nguyên Conceptual ERD v2): xe của bài suy từ kịch bản các stage; thời tiết chọn ở từng stage;
lượt học là bài tập (19 bài học seed, mỗi kịch bản một bài, một stage), vẫn chấm điểm.
**Kiểm tra**: openapi-typescript parse OK.
**Thay đổi hợp đồng API**: có — README.
**Ảnh hưởng Agent-Rules**: không.

### 2026-10-25 · 1.21 · Xác thực: vé mở Unity, khoá tài khoản, phiên 8h, một phiên Launcher, đổi mật khẩu

**Đã làm**: `POST /auth/launch-ticket`, `POST /auth/exchange-ticket` (bảng `launch_tickets`), `PUT /me/password`;
BR-01 khoá (5 sai / 15' → khoá 15', đếm chung Portal + Launcher, 403 `AUTH_ACCOUNT_LOCKED` kèm `lockedUntil`); BR-02
phiên tối đa 8h (`session_started_at` giữ qua xoay vòng); BR-43 một phiên Launcher (`users.launcher_session_id`, claim
`sid`, 401 `AUTH_SESSION_REPLACED`, Unity mất phiên theo); `token_valid_after` thu hồi JWT ngay khi đổi mật khẩu;
Portal nhận refresh token trong cookie `agvs_rt` (HttpOnly, Secure, SameSite=Strict, Path=/api/v1/auth), refresh/logout
không cần body. `LoginRequest.rememberMe` chỉ ghi log. Migration `AuthHardening`. `Jwt:RefreshTokenDays` → `SessionHours`.
**Quyết định**: kiểm tra phiên ở `OnTokenValidated` (1 truy vấn users / request — đủ cho quy mô AGVS, cache sau nếu cần);
đổi mật khẩu trả token mới cho phiên đang gọi (contract.3) thay vì 204 để người dùng không bị out ngay sau khi đổi.
**Kiểm tra**: build 0 warning · test 26/26 (khoá, cửa sổ 15', phiên 8h, phiên Launcher bị thay, vé 1 lần + hết hạn, đổi
mật khẩu) · chạy với Postgres: cookie Portal + refresh qua cookie 200; launcher → vé → Unity đổi vé 200, đổi lần 2 401
`AUTH_TICKET_INVALID`; đăng nhập Launcher máy B → token A + Unity 401 `AUTH_SESSION_REPLACED`, Portal vẫn 200; sai 5
lần → `locked_until` +15'; logout Portal xoá cookie.
**Thay đổi hợp đồng API**: contract.3 — `PUT /me/password` trả 200 `TokenResponse`.
**Ảnh hưởng Agent-Rules**: 01 §7.
**Gợi ý cho người làm tiếp**: Launcher/Unity làm theo luồng vé (Launcher#3, #5; Simulation#6); Web dùng cookie (Web#14).

### 2026-10-25 · CB-1.1 · Bỏ MongoDB — chỉ dùng PostgreSQL

**Đã làm**: Xoá `MongoContext`, `ITelemetryStore`, gói `MongoDB.Driver` + health check Mongo, cấu hình `Mongo`,
service `mongo` trong docker-compose; openapi.yaml sửa mô tả lưu telemetry. Report v6.3 (AGVS_Material) đổi theo.
**Quyết định**: quy mô AGVS nhỏ (~200 KB telemetry / phiên); một CSDL → nộp phiên trong 1 transaction (BR-18a không
còn ghi 2 nơi), bớt hạ tầng + backup. Telemetry/audit log lưu `jsonb`.
**Kiểm tra**: build 0 warning · test 12/12 · API chạy chỉ với Postgres, `/health` ok.
**Thay đổi hợp đồng API**: không (chỉ mô tả).
**Ảnh hưởng Agent-Rules**: 01 §0, §2, §3, §4, §8, §10.

### 2026-10-25 · CB-1.1 · Sửa code cho khớp hợp đồng 0.3

**Đã làm**: JSON enum `UPPER_SNAKE` (`JsonNamingPolicy.SnakeCaseUpper`); Launcher cho mọi vai trò trừ Admin;
`UserProfileDto` thêm `email`, `mustChangePassword`, `role` là enum; `GET /releases/latest` → `GET /client/version`
(`ClientVersionDto`); mã lỗi mới trong `ErrorCodes`; cột `users.must_change_password`, `releases.mandatory`
(migration `AlignContract03`). Test: 12 (thêm Launcher cho Instructor/Trainee, Admin bị chặn).
**Quyết định**: CSDL và claim JWT `role` giữ tên C# (PascalCase) — chỉ JSON đổi, không phải migrate dữ liệu.
**Kiểm tra**: build 0 warning · test 12/12 · format sạch. Chạy với Postgres (Docker): migrate `AlignContract03` OK;
trainee + instructor đăng nhập launcher → 200 (`role: "TRAINEE"`), admin → 403 `AUTH_ROLE_NOT_ALLOWED`, manager portal
→ `TRAINING_MANAGER`; `/me` → 200 / không token 401; `/client/version` → 404 (chưa seed bản client); `/releases/latest` → 404.
**Thay đổi hợp đồng API**: không (làm theo 0.3).
**Ảnh hưởng Agent-Rules**: không.
**Gợi ý cho người làm tiếp**: BR-01 khoá tài khoản, phiên 8h, launch-ticket (1.6).

### 2026-10-25 · 0.3 · Hợp đồng contract.2 — đăng nhập 3 client

**Đã làm**: openapi `1.0.0-contract.2`: refresh token Portal qua cookie httpOnly `agvs_rt`, `LoginRequest.rememberMe`,
một phiên Launcher / tài khoản (`AUTH_SESSION_REPLACED`), khoá đếm chung. README bảng thay đổi.
**Quyết định** (Duy chốt, SRS v6.4 BR-42–44, MSG-79/80): vé mở Unity + Launcher luôn mở + trạng thái; Portal cookie,
cùng tên miền qua reverse proxy; phiên Launcher đơn kiểu Steam/Riot; ô Ghi nhớ; quên mật khẩu → Admin cấp tạm.
**Kiểm tra**: openapi-typescript parse OK.
**Thay đổi hợp đồng API**: có — xem README.
**Ảnh hưởng Agent-Rules**: 01 §6 (mã lỗi), §7.

### 2026-10-25 · 0.3 · Hợp đồng REST API OpenAPI 3

**Đã làm**: `docs/api/openapi.yaml` (OpenAPI 3.0.3, ~90 operation, 16 tag) phủ Release 1.0 theo SRS v6.2: auth + vé
Unity, users + import, releases, audit, xe, kịch bản, cấu hình mô phỏng, bài tập + duyệt, lớp + giao bài, nội dung
client, phiên tập, kết quả, dashboard. `docs/api/README.md`: cách mock/sinh type, quy ước, bảng thay đổi.
**Quyết định**: design-first, file là nguồn chuẩn; `x-permission` theo Table 7; enum `UPPER_SNAKE`; `rowVersion` →
409; lỗi nghiệp vụ 422; DTO Unity không dùng map; session id do client sinh, gửi lại idempotent; Backend chấm lại điểm.
**Kiểm tra**: `openapi-typescript` (của AGVS_Web) parse + sinh type thành công. Không đổi code → build/test không ảnh hưởng.
**Thay đổi hợp đồng API**: có — xem "Đang mở".
**Ảnh hưởng Agent-Rules**: 01 §6 (hợp đồng chuẩn, enum, mã lỗi), §7 (vai trò Launcher, 8h, vé), §8 (session).
**Gợi ý cho người làm tiếp**: task sửa code CB-1.1 khớp hợp đồng; cập nhật SRS 3.8.2 (vé thay token).

### 2026-10-16 · CB-1.1 (bổ sung) · Thư mục Agent-Rules + nhánh develop

**Đã làm**: Gom file quy tắc vào `Agent-Rules/` (00_READ_FIRST, 01_PROJECT_RULES ← AGENTS.md cũ, 02_GIT_WORKFLOW ←
§9 Git cũ, 03_PROGRESS ← PROGRESS.md cũ). Root chỉ còn `AGENTS.md` + `CLAUDE.md` dạng "cổng vào" bắt Agent đọc hết
thư mục. Tạo nhánh `develop` từ `main`; hook pre-push chặn cả `main` và `develop`.
**Quyết định**: Luồng `feature → develop → main`: `main` là bản demo, chỉ Cao Thành Duy merge từ `develop` sau khi
kiểm tra (02 §5). Feature squash vào `develop`; `develop` → `main` dùng merge commit để 2 nhánh không lệch.
**Kiểm tra**: hook với ref `main`/`develop` → bị chặn; nhánh `chore/…` → qua.
**Ảnh hưởng Agent-Rules**: tạo thư mục; 01 §0, §9, §10 sửa; 02 mới.

### 2026-10-15 · CB-1.1 · Code base Backend 3 lớp

**Đã làm**

- Solution `.NET 10`: `AGVS.API` → `AGVS.BLL` → `AGVS.DAL` + `AGVS.BLL.Tests`. `Directory.Build.props` (warning =
  lỗi, Nullable), `global.json`, `.editorconfig` (LF), `dotnet-tools.json` (dotnet-ef).
- DAL: 11 entity (users, classes, refresh_tokens, vehicles, scenarios, scoring_parameters, exercises, assignments,
  attempts, releases), `AgvsDbContext` snake_case + enum dạng chữ, migration `InitialCreate`, dữ liệu tham chiếu
  (2 xe, 4 kịch bản mẫu), MongoDB (`attempt_telemetry`, `attempt_events` + index), repository qua interface.
- BLL: `AppException` + `ErrorCodes`, module **Auth** (đăng nhập theo client launcher/portal, refresh xoay vòng phát
  hiện dùng lại, đăng xuất, hồ sơ), **Releases**, **Seed** (4 tài khoản demo + lớp K18-01 + bản Launcher mẫu).
- API: Minimal API `/api/v1`, JWT + 4 policy, middleware lỗi `{code,message,details}`, rate limit đăng nhập, CORS cho
  Web (5173) + Launcher (1420/tauri), health Postgres + Mongo, OpenAPI `/openapi/v1.json` + Scalar `/scalar`, Serilog.
- `docker-compose.yml` (postgres:5433, mongo, minio, seq), hook `.githooks` (pre-commit định dạng, pre-push chặn
  `main` + build + test).
- 10 unit test cho AuthService.

**Quyết định**

- 3 lớp + chia module trong từng lớp (người dùng chốt). Không MediatR/AutoMapper (giấy phép thương mại) → service +
  ánh xạ tay.
- Một API cho cả 3 client; `client` trong body đăng nhập quyết định vai trò được phép (khớp UI Launcher đã làm).
- Refresh token lưu hash, xoay vòng, dùng lại → thu hồi mọi phiên. Sai tên/sai mật khẩu cùng lỗi, cùng thời gian.
- Postgres cho nghiệp vụ, Mongo cho telemetry; Backend chấm điểm chính thức (task sau).

**Kiểm tra**: `dotnet build` 0 warning · `dotnet test` 10/10 · chạy với Postgres + Mongo (Docker): migrate + seed tự
chạy; `health` → ok; đăng nhập trainee qua launcher → token; `/me` có token → hồ sơ, không token → 401
`AUTH_REQUIRED`; instructor qua launcher → 403 `AUTH_ROLE_NOT_ALLOWED`; sai mật khẩu → 401 `AUTH_INVALID`; thiếu
field → 400 `VALIDATION_FAILED` kèm details; refresh → 200, dùng lại token cũ → 401; CORS cho `localhost:5173` ✔.

**Ảnh hưởng AGENTS.md**: tạo mới toàn bộ.

**Gợi ý cho người làm tiếp**: theo mục "Thêm một module mới" ở AGENTS.md §4. Ưu tiên 1.7 (users + import Excel bằng
ClosedXML) và module lượt tập cho Unity.

---

## Mẫu mục nhật ký

```md
### YYYY-MM-DD · <TASK-ID> · <tên ngắn>

**Đã làm**: …
**Quyết định**: … (vì sao chọn cách này)
**Kiểm tra**: build/test, endpoint đã gọi thử
**Thay đổi hợp đồng API**: không / endpoint, field …
**Ảnh hưởng Agent-Rules**: không / file 01 §… / 02 đã sửa
**Gợi ý cho người làm tiếp**: …
```
