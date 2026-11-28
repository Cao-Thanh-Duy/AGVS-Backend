using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

// Bước sinh từ các lớp bài học Unity (bản chốt — LessonContentApplier.Export, check_key = mã bước của bài học Unity);
// mục tiêu / tuyến tham khảo docs/exercises/AGVS_Scenarios_19.drawio. Đổi bước ở Unity thì xuất lại và sinh lại file này, đừng sửa tay.
public static partial class ReferenceData
{
    /// <summary>Mục tiêu của 19 kịch bản: tuyến, điểm xuất phát, đích (tham số jsonb theo ScenarioObjective của hợp đồng).</summary>
    public static readonly ScenarioObjective[] ScenarioObjectives =
    [
        Obj(1, 1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}"), // S01-F4D-KiemTraXe
        Obj(2, 1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}"), // S02-F4D-KhoiDong
        Obj(3, 1, "FOLLOW_PATH", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}"), // S03-F4D-TienLuiLai
        Obj(4, 1, "PARK_IN_BOX", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":0.5}"), // S04-F4D-DungDoTatMay
        Obj(5, 1, "STOP_AT_LINE", "{\"routeCode\":\"ULD-LOADER-A320\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"ULD-LOADER-A320\",\"toleranceM\":0.5,\"maxSpeedKmh\":5}"), // S05-F4D-DollyXeNangULD
        Obj(6, 1, "STOP_AT_LINE", "{\"routeCode\":\"BELT-LOADER-A320\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"BELT-LOADER-A320\",\"toleranceM\":0.15,\"maxSpeedKmh\":5}"), // S06-F4D-XeHangBangChuyen
        Obj(7, 1, "PARK_IN_BOX", "{\"routeCode\":\"GPU-A320\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"GPU-A320\",\"toleranceM\":0.5,\"maxSpeedKmh\":5}"), // S07-F4D-RoMoocGPU
        Obj(8, 1, "PARK_IN_BOX", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"DOLLY-BAY\",\"toleranceM\":0.5}"), // S08-F4D-LuiDollyVaoO
        Obj(9, 1, "HITCH_DOLLY", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"DOLLY-BAY\"}"), // S09-F4D-NoiThaoRoMooc
        Obj(10, 1, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"maxSpeedKmh\":20}"), // S10-F4D-KeoDuongCongVu
        Obj(10, 2, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1-RETURN\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"PARKING-AREA\",\"maxSpeedKmh\":20}"), // S10-F4D-KeoDuongCongVu
        Obj(11, 1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}"), // S01-F16D-KiemTraXeVaCan
        Obj(12, 1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}"), // S02-F16D-KhoiDong
        Obj(13, 1, "FOLLOW_PATH", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"maxSpeedKmh\":25}"), // S03-F16D-TienLuiCheDoLai
        Obj(14, 1, "PARK_IN_BOX", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":0.5}"), // S04-F16D-DungDoTatMay
        Obj(15, 1, "REACH_ZONE", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"WAITING-POINT\",\"toleranceM\":1,\"maxSpeedKmh\":25}"), // S05-F16D-ChayKemCan
        Obj(16, 1, "HITCH_TOWBAR", "{\"routeCode\":\"TOWBAR-APPROACH\",\"startPointCode\":\"WAITING-POINT\",\"targetCode\":\"STAND-20-NOSE\",\"maxSpeedKmh\":5}"), // S06-F16D-TiepCanNoiCan
        Obj(17, 1, "FOLLOW_PATH", "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-20-NOSE\",\"targetCode\":\"PB-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}"), // S07-F16D-PushbackA320
        Obj(18, 1, "FOLLOW_PATH", "{\"routeCode\":\"TOW-FWD-01\",\"startPointCode\":\"STAND-30-NOSE\",\"targetCode\":\"TOW-FWD-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}"), // S08-F16D-KeoTienA320
        Obj(19, 1, "HITCH_TOWBAR", "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-20-NOSE\"}"), // S09-F16D-LapThaoCan
        Obj(20, 1, "REACH_ZONE", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"toleranceM\":3,\"maxSpeedKmh\":25}"), // S10-F16D-LapCanTaiBai
        Obj(21, 1, "HITCH_TOWBAR", "{\"routeCode\":\"TOWBAR-APPROACH\",\"startPointCode\":\"WAITING-POINT\"}"), // S11-F16D-ChuyenCanMocTruoc
        Obj(22, 1, "REACH_ZONE", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":3,\"maxSpeedKmh\":25}"), // S12-F16D-CatCanVeBai
        Obj(23, 1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}"), // S11-F4D-KhoiDongTaiBai
        Obj(24, 1, "HITCH_DOLLY", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":5}"), // S12-F4D-NoiDollyRaTapKet
        Obj(25, 1, "REACH_ZONE", "{\"routeCode\":\"ULD-LOADER-A320\",\"startPointCode\":\"ULD-LOADER-A320\",\"targetCode\":\"RED-LINE\",\"toleranceM\":2,\"maxSpeedKmh\":5}"), // S13-F4D-RoiXeNangVeDiemCho
        Obj(26, 1, "COMPLETE_STEPS", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":5}"), // S14-F4D-TraDollyVeBai
        Obj(27, 1, "COMPLETE_STEPS", "{\"routeCode\":\"TOW-FWD-01\",\"startPointCode\":\"TOW-FWD-01\",\"targetCode\":\"TOW-FWD-01\",\"toleranceM\":4,\"maxSpeedKmh\":5}"), // S13-F16D-ThaoCanSauKeoTien
        Obj(28, 1, "HITCH_DOLLY", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"RED-LINE\",\"toleranceM\":2,\"maxSpeedKmh\":20}"), // S15-F4D-NoiMoocHangRaBangChuyen
        Obj(29, 1, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1-RETURN\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":20}"), // S16-F4D-TraMoocHangVeBai
        Obj(30, 1, "HITCH_DOLLY", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"RED-LINE\",\"toleranceM\":2,\"maxSpeedKmh\":20}"), // S17-F4D-NoiGpuRaTauBay
        Obj(31, 1, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1-RETURN\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":20}"), // S18-F4D-ThaoGpuVeBai
    ];

    /// <summary>Các bước của 19 kịch bản theo bài học Unity (bài có nhánh — tiến / lùi, đi / về, lắp / tháo — gộp các nhánh), gắn mục tiêu 1. check_key = mã bước Unity.</summary>
    public static readonly ScenarioStep[] ScenarioSteps =
    [
        Step(1, 1, "Đi quanh xe: xem gầm xe và khoang động cơ tìm rò rỉ", "M-095 §4.1; §4.3 gạch 1", null, "walk"),
        Step(1, 2, "Kiểm tra 4 lốp và chèn bánh (thiếu thì đặt chèn)", "M-095 §4.1; §4.3 gạch 2; §5.1 u)", null, "tyres"),
        Step(1, 3, "Kiểm tra bình chữa cháy trên xe", "M-095 §4.1; ch.7", null, "extinguisher"),
        Step(1, 4, "Kiểm tra nước làm mát ở bình nước phụ (giữa min – max)", "M-095 §4.4", null, "coolant"),
        Step(1, 5, "Xem gương, kính, gạt mưa; lên xe chỉnh gương trái, phải", "M-095 §4.4; §4.3 gạch 3", null, "cabin"),
        Step(1, 6, "Bật khoá điện (không khởi động), đọc đèn báo và đồng hồ nhiên liệu", "M-095 §2.4; §4.3 gạch 4, 5", null, "dash"),
        Step(1, 7, "Thử còi, xi-nhan trái / phải, đèn pha cốt, đèn nhận biết (16), gạt mưa (19)", "M-095 §4.1; §4.3 gạch 6", null, "controls"),
        Step(1, 8, "Thử phanh khi máy tắt, làm quen chân ga và cần số (không chuyển số), tắt khoá điện", "M-095 §4.4; §4.3 gạch 7, 8", null, "brakes"),
        Step(1, 9, "Báo hư hỏng, kết luận tình trạng xe, xuống xe", "M-095 §5.2.1 mục 4; ch.7", null, "report"),
        Step(2, 1, "Quan sát cần số", "M-095 §3.1, tr. 3-1", null, "look-gear"),
        Step(2, 2, "Đưa cần số về N", "M-095 §3.1, tr. 3-1", "Interior_GearLever", "gear-n"),
        Step(2, 3, "Kéo phanh tay", "M-095 §3.1, tr. 3-1", "Interior_HandBrake_Lever", "parking-brake"),
        Step(2, 4, "Bật công tắc nguồn chính", "M-095 §3.1, tr. 3-1", "Dash_MainSwitch", "main-switch"),
        Step(2, 5, "Xoay chìa khoá ¼ vòng sang ON", "M-095 §3.1, tr. 3-1", "Interior_Key", "key-on"),
        Step(2, 6, "Chờ đèn xông tắt", "M-095 §3.1, tr. 3-1", null, "wait-glow"),
        Step(2, 7, "Xoay chìa sang START, giữ đến khi máy nổ (không quá 30 giây)", "M-095 §3.1, tr. 3-1 – 3-2", "Interior_Key", "start"),
        Step(2, 8, "Kiểm tra đèn báo và đồng hồ", "M-095 §2.4 (tr. 2-8 – 2-10); §3.1", null, "check"),
        Step(3, 1, "Đọc đèn báo và đồng hồ trước khi chạy", "M-095 §2.4; §3.2", null, "check"),
        Step(3, 2, "Vào R, nhả phanh tay, lùi thẳng ra khỏi ô giữa hai hàng cọc tới khung trắng, ≤ 5 km/h", "M-095 §3.3", null, "reverse"),
        Step(3, 3, "Phanh dừng hẳn, về N, cài phanh tay", "M-095 §3.4", null, "park"),
        Step(3, 4, "Đạp phanh, vào D, nhả phanh tay, từ từ tăng ga", "M-095 §3.2", null, "start"),
        Step(3, 5, "Quay đầu sang trái theo làn cua: giảm ga, đánh lái đều, ≤ 5 km/h", "M-095 ch.7 lưu ý khi di chuyển 3", null, "curve"),
        Step(3, 6, "Chạy thẳng, thử phanh: dừng êm đúng vạch", "M-095 §3.4; SRS Table 26", null, "brake-test"),
        Step(3, 7, "Xe đứng yên, giữ phanh: thử số L rồi về D", "M-095 §3.2", null, "low-gear"),
        Step(3, 8, "Quay đầu lần nữa theo làn cua, về làn trước ô 3, ≤ 5 km/h", "M-095 ch.7 lưu ý khi di chuyển 3", null, "curve-2"),
        Step(3, 9, "Chạy về khung trắng trước ô 3, đầu xe hướng vào ô; về N, cài phanh tay", "M-095 §3.2, §3.4", null, "return"),
        Step(4, 1, "Đạp phanh, vào số D, nhả phanh tay, đi chậm vào bãi", "M-095 §3.2", null, "start"),
        Step(4, 2, "Quan sát, xác định ô đỗ quy định", "M-095 §5.1 c), y)", null, "look"),
        Step(4, 3, "Lái thẳng vào giữa ô, không lấn vạch", "M-095 §5.2.2", null, "enter"),
        Step(4, 4, "Nhả ga, đạp phanh từ từ cho xe dừng hẳn trong ô", "M-095 §3.4; ch.7", null, "stop"),
        Step(4, 5, "Trả cần số về N", "M-095 §3.4", null, "neutral"),
        Step(4, 6, "Gài phanh tay", "M-095 §3.4", null, "parking-brake"),
        Step(4, 7, "Xoay khoá điện về tắt máy, rút chìa khoá", "M-095 §3.4", null, "engine-off"),
        Step(4, 8, "Xuống xe, đặt chèn bánh", "M-095 §5.2.2; §5.1 v)", null, "chock"),
        Step(5, 1, "Dừng chờ ngoài vạch đỏ đến khi có tín hiệu", "M-095 §5.2.2 b mục 3; §5.1 n)", null, "wait"),
        Step(5, 2, "Về D, nhả phanh tay, vào khu phục vụ ≤ 5 km/h", "M-095 §5.2.2 (5 km/h); §5.1 i); ch.7 Nghiêm cấm 2", null, "enter"),
        Step(5, 3, "Tiến thẳng tới xe nâng hàng theo tín hiệu tay", "M-095 §8.2.1; M-095 §5.2.2 b mục 3; ch.7 mục 5", null, "approach"),
        Step(5, 4, "Mất tín hiệu: dừng ngay, chờ có tín hiệu lại", "M-095 §5.2.2 b mục 3", null, "signal-lost"),
        Step(5, 5, "Dừng đúng điểm trước xe nâng, về N, cài phanh tay", "M-095 §5.2.2; §3.4", null, "stop"),
        Step(6, 1, "Chờ ngoài vạch đỏ, quan sát tàu bay và xe băng chuyền", "M-095 §5.2.2 mục 3; §5.1 n)", null, "observe"),
        Step(6, 2, "Nhận tín hiệu, giữ phanh chân, về D, nhả phanh tay", "M-095 §5.2.2 mục 3; §3.2", null, "signal"),
        Step(6, 3, "Tiếp cận chậm ≤ 5 km/h, song song thân tàu bay", "M-095 §5.2.2 mục 3; ch.7 Nghiêm cấm 2", null, "approach"),
        Step(6, 4, "Mất tín hiệu: dừng ngay trong 3 giây, chờ", "M-095 §5.2.2 mục 3; SRS 3.12.11", null, "signal-lost"),
        Step(6, 5, "Dừng hẳn khi cửa moóc cách đầu băng chuyền 10 – 15 cm", "M-095 §5.2.2 mục 3; §3.4", null, "stop"),
        Step(6, 6, "Về N, cài phanh tay, ra tín hiệu Sẵn sàng", "M-095 §3.4; §5.1 v); M-095 §5.2.2 mục 5", null, "ready"),
        Step(6, 7, "Ngồi yên ở ghế lái trong lúc bốc xếp", "M-095 ch.7 Nghiêm cấm 3; §5.1 m)", null, "loading"),
        Step(6, 8, "Có tín hiệu rời đi: về D, nhả phanh tay, rời ≤ 5 km/h ra ngoài vạch đỏ", "M-095 §5.2.2 mục 5", null, "leave"),
        Step(6, 9, "Dừng hẳn ngoài vạch đỏ, về N, cài phanh tay", "M-095 §3.4; M-095 §5.2.2", null, "park"),
        Step(7, 1, "Chờ tàu bay dừng, chèn bánh, tắt máy, tắt đèn chống va chạm", "M-095 §5.1 n) gạch 1", null, "wait"),
        Step(7, 2, "Nhận tín hiệu tiến: đạp phanh, vào D, nhả phanh tay", "M-095 §5.1 n) gạch 4; §5.2.4", null, "signal"),
        Step(7, 3, "Tiếp cận từ phía sau, đi vòng ngoài đầu cánh, ≤ 5 km/h", "M-095 §5.2.4; §5.1 b), i); SRS BR-14", null, "approach"),
        Step(7, 4, "Có tín hiệu dừng: dừng ngay trong 3 giây, chờ tín hiệu lại", "M-095 §5.1 n) gạch 4; SRS 3.12.11", null, "hold"),
        Step(7, 5, "Đánh lái vừa phải, đưa GPU vào ô dọc trục tàu bay", "M-095 §5.2.4; ch.7 lưu ý khi di chuyển 3", null, "position"),
        Step(7, 6, "Phanh nhẹ, dừng hẳn khi GPU nằm trong ô", "M-095 §3.4; §5.1 b); ch.7", null, "stop"),
        Step(7, 7, "Về N, cài phanh tay, ngồi yên ở ghế lái", "M-095 §3.4; §5.1 v)", null, "park"),
        Step(8, 1, "Dừng hẳn trước ô, quan sát hai bên và phía sau qua gương", "M-095 §5.1 c); §5.2.2", null, "observe"),
        Step(8, 2, "Đạp giữ phanh, chuyển R khi xe đã dừng hẳn", "M-095 §3.3; ch.7 mục 5", null, "reverse"),
        Step(8, 3, "Nhả phanh tay", "M-095 §3.3", null, "release"),
        Step(8, 4, "Lùi thật chậm thẳng vào ô", "M-095 §8.2.1; §3.3", null, "back"),
        Step(8, 5, "Trả lái từ từ cho xe đi theo dolly, giữ góc gập nhỏ", "M-095 ch.7 mục 3; Phụ lục 1 §1.2", null, "follow"),
        Step(8, 6, "Lệch / gập góc: dừng, D tiến chỉnh rồi R lùi lại (tối đa 2 lần)", "M-095 ch.7 mục 5", null, "align"),
        Step(8, 7, "Dolly nằm trọn trong ô, thẳng hàng: dừng hẳn, về N, cài phanh tay", "M-095 §3.4; §5.2.2", null, "park"),
        Step(9, 1, "NỐI · Quan sát gương, về R, nhả phanh tay", "M-095 §3.3; ch.7 mục 5", null, "reverse"),
        Step(9, 2, "Lùi chậm tới càng, dừng khi móc sát vòng càng", "M-095 §5.1 b); §8.2.1", null, "approach"),
        Step(9, 3, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", "M-095 §5.1 m); ch.7 mục 3; §5.2.2", null, "leave-cab"),
        Step(9, 4, "Rút chốt, đặt vòng càng vào móc, cắm chốt", "M-095 Phụ lục 3 §3.5", null, "hitch"),
        Step(9, 5, "Kiểm tra chốt khoá ULD trên dolly", "M-095 §5.2.2; Phụ lục 3 §3.3", null, "uld"),
        Step(9, 6, "Nhả phanh tay dolly", "M-095 Phụ lục 1 §1.3.5; Phụ lục 3 §3.6", null, "dolly-brake-off"),
        Step(9, 7, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", "M-095 §3.1", null, "board"),
        Step(9, 8, "THÁO · N, phanh tay, tắt máy; xuống xe, chèn bánh", "M-095 §5.1 j), m); ch.7 mục 3", null, "secure"),
        Step(9, 9, "Cài phanh tay dolly, chèn bánh dolly", "M-095 §5.2.4; Phụ lục 1 §1.3.5", null, "dolly-secure"),
        Step(9, 10, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", "M-095 Phụ lục 3 §3.5", null, "unhitch"),
        Step(9, 11, "Cất chèn bánh, lên xe, tiến tách ~2 m, N + phanh tay", "M-095 §3.2; §3.4", null, "pull-away"),
        Step(10, 1, "Kiểm tra đoàn xe; đạp phanh, vào D, nhả phanh tay, tăng ga từ từ", "M-095 §3.2; §5.1 j)", null, "start"),
        Step(10, 2, "Ra khỏi bãi GSE ≤ 10 km/h, vào đường nối, cua rộng", "M-095 §5.1 f); SRS BR-14", null, "leave-yard"),
        Step(10, 3, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", "M-095 §5.1 e), f)", null, "crossing"),
        Step(10, 4, "Hết tàu bay: qua chỗ cắt không dừng, chạy trên SVC-1 ≤ 20 km/h trong làn", "M-095 §5.1 e), g); §5.2.2; SRS BR-14", null, "road"),
        Step(10, 5, "Tới khu phục vụ tàu bay: giảm tốc, không đi dưới thân, cánh tàu bay", "M-095 §5.2.2; §5.1 h), i)", null, "approach"),
        Step(10, 6, "Nhả ga, phanh êm, dừng thẳng đoàn xe ở điểm chờ ngoài vạch đỏ", "M-095 §5.1 g); §5.2.2", null, "stop"),
        Step(10, 7, "Về N, cài phanh tay, giữ máy nổ, ngồi lại ghế lái", "M-095 §3.4; §5.1 v)", null, "park"),
        Step(11, 1, "Đọc phiếu nhiệm vụ, xác nhận trạng thái an toàn", "M-096 §2.4.3 – 2.4.4; §2.5.1; §7.4 tr.7-5", null, "task"),
        Step(11, 2, "Kiểm tra gầm xe và khoang động cơ", "M-096 §7.1; §7.3 tr.7-1 – 7-2", null, "underbody"),
        Step(11, 3, "Kiểm tra dầu động cơ và nước làm mát khi máy nguội", "M-096 §7.1; §7.4 tr.7-4 – 7-5", null, "fluids"),
        Step(11, 4, "Kiểm tra ngoại thất, 4 lốp và thiết bị an toàn", "M-096 §2.3.2.7; §7.1; §7.3; §7.4 tr.7-3, 7-6", null, "exterior"),
        Step(11, 5, "Kiểm tra mức dầu và đường ống thủy lực", "M-096 §2.3.2.9, §2.3.2.11; §7.1 tr.7-1", null, "hydraulic"),
        Step(11, 6, "Lên cabin, nhận biết điều khiển, bật điện đọc màn hình (không đề)", "M-096 §2.4.1 – 2.4.12; §2.5.1", null, "cabin"),
        Step(11, 7, "Thử còi, đèn, gạt mưa, bàn đạp; trả điện OFF, xuống xe", "M-096 §2.4.1, §2.4.12; §7.3 tr.7-3", null, "electric"),
        Step(11, 8, "Đọc nhãn, chọn cần kéo dùng cho A320", "M-096 §12.3.1; §12.4.1; §12.6 tr.12-11", null, "select-bar"),
        Step(11, 9, "Kiểm tra thân cần và hai đầu nối", "M-096 §12.3.3 – 12.3.5; §12.5.1 – 12.5.2; §12.6", null, "bar-body"),
        Step(11, 10, "Kiểm tra chốt cắt và chốt dẫn hướng", "M-096 §12.3.6; §12.5.3; §12.6", null, "shear-pin"),
        Step(11, 11, "Kiểm tra chốt dự phòng (số lượng, chủng loại)", "M-096 §12.6 tr.12-11", null, "spare-pin"),
        Step(11, 12, "Kiểm tra thủy lực nâng hạ và 2 bánh cần", "M-096 §12.3.4 tr.12-5; §12.5.2; §12.6", null, "bar-hydraulic"),
        Step(11, 13, "Báo hư hỏng (đối tượng, vị trí, loại)", "M-096 §7.3; §7.4 tr.7-6; §12.6; SRS §3.12.2", null, "report"),
        Step(11, 14, "Kết luận riêng xe và cần, bàn giao trạng thái", "M-096 §7.1, §7.3 – 7.4, §12.6; SRS §3.12.2", null, "conclude"),
        Step(12, 1, "Xác nhận xe đã kiểm tra đạt, được phép khởi động", "M-096 ch.10, tr.10-1; SRS BR-13", null, "ready"),
        Step(12, 2, "Thu chèn bánh khi máy còn tắt, lên ghế lái, thắt dây", "SRS §3.11.1; M-096 §2.3.2.2, §7.3", null, "board"),
        Step(12, 3, "Xác nhận phanh tay ON và cần số N", "M-096 §2.5.1 gạch 1 – 2, tr.2-20", null, "brake-gear"),
        Step(12, 4, "Bật công tắc cắt mát (21) sang ON", "M-096 §2.4.12, tr.2-20", null, "isolator"),
        Step(12, 5, "Xoay khoá điện (17) sang ON, đọc đèn và màn hình", "M-096 §2.5.1 gạch 3, tr.2-20; §2.4.5", null, "key-on"),
        Step(12, 6, "Đề START không quá 30 giây, thả tay khi máy nổ", "M-096 §2.5.1 gạch 4 và lưu ý, tr.2-20 – 2-21", null, "start"),
        Step(12, 7, "Để máy chạy không tải hâm nóng, không đạp ga", "M-096 §2.5.1 gạch 5, tr.2-20", null, "warm-up"),
        Step(12, 8, "Kiểm tra đèn báo và đồng hồ sau khi nổ máy", "M-096 §2.5.1; §2.4.5, §2.4.7; ch.10 tr.10-1", null, "gauges"),
        Step(12, 9, "Quan sát tiếng máy, rung và khí xả ở không tải", "M-096 §7.1 (khoang động cơ c, e); §7.3", null, "observe"),
        Step(12, 10, "Kết luận sẵn sàng, bàn giao sang bài chạy xe", "M-096 §2.5.1; §2.5.2; trạng thái vào S03", null, "handover"),
        Step(13, 1, "Đọc bảng đồng hồ: tốc độ, số, phanh tay, chế độ lái", "M-096 §2.4.2 – 2.4.6; §2.5.2", null, "gauges"),
        Step(13, 2, "Chọn chế độ lái 2 bánh trước cho đường công vụ", "M-096 §2.5.2; §2.4.6", null, "mode"),
        Step(13, 3, "Đạp giữ phanh, vào số tiến, nhả phanh tay, tăng ga từ từ", "M-096 §2.5.3; §2.5.2 lưu ý", null, "start"),
        Step(13, 4, "Chạy thẳng tới khoảng 20 km/h, phanh dừng êm đúng vạch thử phanh", "M-096 §8.1.2 b); §2.5.5; SRS Table 26", null, "brake-test"),
        Step(13, 5, "Dừng hẳn, chọn 4 bánh, chạy thử ngắn, dừng, trả về 2 bánh trước", "M-096 §2.5.2; §2.4.6; SRS Table 26", null, "four-wheel"),
        Step(13, 6, "Qua khúc cua phải bằng 2 bánh trước, giữ trong làn", "M-096 §8.1.2 a); §2.5.3", null, "curve"),
        Step(13, 7, "Tránh cọc chắn bằng cua bò, rồi trả về 2 bánh trước", "M-096 §2.5.2 (chướng ngại phía trước); §2.4.6", null, "crab"),
        Step(13, 8, "Dừng hẳn ở đầu làn lùi, vào số lùi, lùi thẳng giữa hai hàng cọc", "M-096 §2.5.4; §2.4.3", null, "reverse"),
        Step(13, 9, "Lùi hết làn, phanh dừng, về N, cài phanh tay", "M-096 §2.5.5", null, "park-reverse"),
        Step(13, 10, "Chạy về đích bằng 2 bánh trước, dừng hướng vào bãi, N, phanh tay", "M-096 §2.5.3; §2.5.5; trạng thái vào S04", null, "return"),
        Step(14, 1, "Xác nhận ô đỗ được giao và đường vào", "M-096 §2.5.2 – 2.5.3", null, "confirm"),
        Step(14, 2, "Giữ phanh, nhả phanh tay, vào số tiến, tăng ga từ từ", "M-096 §2.5.3, tr.2-21", null, "start"),
        Step(14, 3, "Tiến chậm, căn xe thẳng giữa ô", "M-096 §2.5.3; ch.10 lưu ý f)", null, "align"),
        Step(14, 4, "Nhả ga, từ từ phanh chân dừng hẳn trong ô", "M-096 §2.5.5 dòng 1, tr.2-22", null, "stop"),
        Step(14, 5, "Giữ phanh chân, trả cần số về N", "M-096 §2.5.5 dòng 2, tr.2-22", null, "neutral"),
        Step(14, 6, "Cài phanh tay ON, rồi mới nhả phanh chân", "M-096 §2.5.5 dòng 3; §2.4.4", null, "parking-brake"),
        Step(14, 7, "Tắt khoá điện (17) về OFF, xác nhận máy dừng", "M-096 §2.5.5 dòng 4; §2.4.12", null, "key-off"),
        Step(14, 8, "Xuống xe, ngắt công tắc cắt mát (21) ở hông phải", "M-096 §2.5.5 dòng cuối; §2.4.12", null, "isolator"),
        Step(14, 9, "Lấy 2 chèn trên giá, đặt trước và sau bánh sau trái", "SRS Table 26; M-096 ch.10, tr.10-1 – 10-2", null, "chocks"),
        Step(15, 1, "Xuống xe kiểm tra cần kéo đã khoá chắc vào chốt đuôi", "M-096 §8.2.2 b mục 1; §8.4.2 e", null, "check-bar"),
        Step(15, 2, "Khi xe đang dừng, chọn lái 2 bánh trước (không dùng cua bò)", "M-096 §2.5.2", null, "mode"),
        Step(15, 3, "Bật đèn xoay, vào số, nhả phanh tay, đi theo luồng ≤ 25 km/h", "M-096 §8.2.2 b mục 1; ch.10", null, "depart"),
        Step(15, 4, "Tới giao cắt vệt lăn: giảm tốc / dừng nhường tàu bay", "M-096 §8.2.2 b mục 1; M-095 §5.1 e)", null, "crossing"),
        Step(15, 5, "Dừng nhường luồng hành khách, không cắt ngang", "M-096 §8.2.2 b mục 1; M-095 §5.1 h)", null, "crosswalk"),
        Step(15, 6, "Vào khúc cua hẹp với góc rộng, cần kéo không quét vật cản", "M-096 §2.2; §9.1; M-095 §5.1 f)", null, "curve"),
        Step(15, 7, "Trước vạch 7,5 m: nhích chậm, đạp phanh thử hiệu lực", "M-096 §8.2.2 b mục 2", null, "brake-test"),
        Step(15, 8, "Tới chỗ chờ trước vạch 7,5 m: dừng hẳn, N, phanh tay ON", "M-096 §8.2.2 b mục 2; §8.5.3 bước 30", null, "arrive"),
        Step(16, 1, "Nhích chậm, thử phanh trước vạch 7,5 m", "M-096 §8.2.2 b mục 2", null, "brake-test"),
        Step(16, 2, "Tiến vào cách càng mũi ~6 m, về N, phanh tay", "M-096 §8.2.2 b mục 2; ch.10", null, "park-6m"),
        Step(16, 3, "Lắp cần vào càng mũi, kiểm tra chốt ngắt lái", "M-096 §8.3.1; ch.10", null, "fit-bar"),
        Step(16, 4, "Lên xe, cất chèn bánh, chờ cầu hành khách rút", "M-096 §8.3.2; ch.10", null, "board"),
        Step(16, 5, "Tiến rất chậm vào vòng móc (dưới 5 km/h)", "M-096 §8.3.2 b; §8.5.2; §8.6", null, "approach"),
        Step(16, 6, "Phanh tay ON, báo đã nối, cài chốt kéo", "M-096 §8.3.2 c; §8.3.1 f", null, "couple"),
        Step(16, 7, "Nâng hết bánh cần kéo", "M-096 ch.10; §8.3.1 f", null, "lift-wheels"),
        // GĐ5 5c (Unity cs:562): nhánh TIẾN có thêm bước bơm nâng vòng móc trước khi tiếp cận — thêm ở cuối để giữ số thứ tự bước
        // bắt buộc của bài đã soạn (RequiredStepOrders); Unity chạy bước theo checkKey của lớp bài học
        Step(16, 8, "Chờ người hỗ trợ bơm nâng vòng móc ngang chốt móc trước", "M-096 §8.3.2 a – b", null, "pump-eye"),
        Step(17, 1, "Kiểm tra trước khi đẩy", "M-096 §8.5.2; §8.6 bước 1, 3, 4; §2.5.2", null, "check"),
        Step(17, 2, "Chờ tín hiệu, giữ xe đứng yên", "M-096 §8.5.3 bước 2 – 5; SRS BR-15", null, "signal"),
        Step(17, 3, "Nhả phanh tay, vào số tiến, đi chậm", "M-096 §8.5.3 bước 7, 8; SRS BR-14", null, "start"),
        Step(17, 4, "Đẩy thẳng theo vạch dẫn", "M-096 §8.5.3 bước 13 – 17; §8.6 lưu ý", null, "straight"),
        Step(17, 5, "Vào cua: đánh lái nhẹ và đều", "M-096 §8.5.3 bước 15, 16, 18; SRS 3.12.6 (TOW_ANGLE)", null, "curve"),
        Step(17, 6, "Giảm tốc, dừng đúng mốc dừng", "M-096 §8.5.3 bước 19, 20; SRS 3.12.6 (STOP_POSITION)", null, "stop"),
        Step(17, 7, "Về số N, cài phanh tay", "M-096 §8.5.3 bước 21", null, "park"),
        Step(17, 8, "Báo hiệu lệnh kết thúc cho tổ bay", "M-096 §8.5.3 bước 22 – 26", null, "calls"),
        Step(18, 1, "Kiểm tra trước khi kéo", "M-096 §8.6 bước 1 – 3; §2.5.2", null, "check"),
        Step(18, 2, "Xem tuyến kéo và mốc dừng", "M-096 §8.6 bước 4", null, "route"),
        Step(18, 3, "Chờ tín hiệu, giữ xe đứng yên", "M-096 §8.6 bước 5 – 7; SRS BR-15", null, "signal"),
        Step(18, 4, "Nhả phanh tay, vào số tiến, đi chậm", "M-096 §8.6 bước 8, 9; SRS BR-14", null, "start"),
        Step(18, 5, "Kéo thẳng theo vạch dẫn", "M-096 §8.6 bước 11 – 17 và lưu ý", null, "straight"),
        Step(18, 6, "Vào cua nhẹ bằng 2 bánh trước", "M-096 §2.5.2; §8.6 bước 9, 15, 18", null, "curve"),
        Step(18, 7, "Dừng đúng mốc, về N, cài phanh tay", "M-096 §8.6 bước 19 – 21; SRS 3.12.6 (STOP_POSITION)", null, "stop"),
        Step(18, 8, "Báo hiệu lệnh kết thúc cho tổ bay", "M-096 §8.6 bước 21 – 26", null, "calls"),
        Step(19, 1, "Xác nhận xe đã giữ và cần đúng loại", "M-096 §12.6; §8.4.2; SRS §3.12.5", null, "l01-check"),
        Step(19, 2, "Mở chốt đuôi, bơm chỉnh cao vòng kéo", "M-096 §12.5.1; §8.4.2 b–c", null, "l02-open"),
        Step(19, 3, "Đưa vòng kéo vào đúng móc sau", "M-096 §12.5.1; §8.4.2 d; SRS §3.12.5", null, "l03-insert"),
        Step(19, 4, "Đóng chốt và cài khoá giữ", "M-096 §12.5.1; §8.4.2 e", null, "l04-lock"),
        Step(19, 5, "Lắc nhẹ để thử khoá", "M-096 §12.5.1, tr.12-8", null, "l05-shake"),
        Step(19, 6, "Nhận OK, sẵn sàng bàn giao", "M-096 §8.4.2 f; SRS Table 27", null, "l06-ready"),
        Step(19, 7, "Xác nhận đã dừng và được phép tháo", "M-096 §8.5.3 bước 20–26; SRS §3.12.5", null, "t01-permit"),
        Step(19, 8, "Tháo cần khỏi xe trước", "M-096 §12.5.1; §8.4.1 a; §8.5.3 bước 26", null, "t02-detach-tug"),
        Step(19, 9, "Đưa xe ra điểm tổ bay nhìn thấy", "M-096 §8.5.3 bước 27", null, "t03-move"),
        Step(19, 10, "Mở khoá đầu nối càng mũi, đỡ cần bằng bánh", "M-096 §8.4.1 b–c; §12.5.2", null, "t04-unlock"),
        Step(19, 11, "Rút cần khỏi càng mũi", "M-096 §8.4.1 d; §12.5.2", null, "t05-withdraw"),
        Step(19, 12, "Đưa cần về móc đuôi xe", "M-096 §8.4.2 a–d; §8.5.3 bước 28", null, "t06-stow"),
        Step(19, 13, "Khoá móc đuôi và lắc thử", "M-096 §8.4.2 e–f; §12.5.1", null, "t07-lock"),
        Step(19, 14, "Xác nhận trả lái tàu bay và bàn giao", "M-096 §8.5.3 bước 29–31", null, "t08-handover"),
        Step(20, 1, "Xác nhận xe đã giữ và cần đúng loại", "M-096 §12.6; §8.4.2; SRS §3.12.5", null, "l01-check"),
        Step(20, 2, "Mở chốt đuôi, bơm chỉnh cao vòng kéo", "M-096 §12.5.1; §8.4.2 b–c", null, "l02-open"),
        Step(20, 3, "Đưa vòng kéo vào đúng móc sau", "M-096 §12.5.1; §8.4.2 d; SRS §3.12.5", null, "l03-insert"),
        Step(20, 4, "Đóng chốt và cài khoá giữ", "M-096 §12.5.1; §8.4.2 e", null, "l04-lock"),
        Step(20, 5, "Lắc nhẹ để thử khoá", "M-096 §12.5.1, tr.12-8", null, "l05-shake"),
        Step(20, 6, "Nhận OK, sẵn sàng chạy ra cổng", "M-096 §8.4.2 f; SRS Table 27", null, "l06-ready"),
        Step(20, 7, "Bật đèn xoay, vào số, nhả phanh tay, chạy kèm cần ≤ 25 km/h", "M-096 §8.2.2 b mục 1; ch.10", null, "y07-depart"),
        Step(20, 8, "Tới cổng bãi GSE-1: dừng hẳn, N, phanh tay ON", "M-096 §8.2.2 b mục 1; SRS Table 27", null, "y08-gate"),
        Step(21, 1, "Xác nhận xe đã giữ trước khi chuyển cần", "M-096 §8.4.2 a; §8.2.2 b mục 2", null, "m01-hold"),
        Step(21, 2, "Mở khoá, rút chốt móc đuôi, tách vòng kéo", "M-096 §12.5.1; §8.4.2 a – d", null, "m02-unhitch-rear"),
        Step(21, 3, "Đưa cần vòng ra phía trước xe", "M-096 §8.3.2", null, "m03-carry"),
        Step(21, 4, "Mở chốt móc trước, bơm nâng vòng kéo ngang chốt", "M-096 §12.5.1; §8.4.2 b – c", null, "m04-pump"),
        Step(21, 5, "Đưa vòng kéo vào móc trước", "M-096 §12.5.1; §8.4.2 d", null, "m05-insert"),
        Step(21, 6, "Đóng chốt, cài khoá, lắc thử", "M-096 §12.5.1, tr.12-8; §8.4.2 e", null, "m06-lock"),
        Step(21, 7, "Nhận OK, sẵn sàng tiếp cận tàu bay", "M-096 §8.4.2 f; §8.3.2", null, "m07-ready"),
        Step(22, 1, "Xác nhận xe đã giữ trước khi tháo cần", "M-096 §8.4.2 a", null, "k01-hold"),
        Step(22, 2, "Rút chốt móc đuôi, tách cần, để cần ở chỗ cất", "M-096 §12.5.1; §8.4.1 a", null, "k02-unhitch"),
        Step(22, 3, "Nhận OK, người hỗ trợ rời đường xe", "M-096 §8.4.2 f; SRS Table 27", null, "k03-ready"),
        Step(22, 4, "Vào số, nhả phanh tay, chạy không tải ≤ 25 km/h về đích làn tập", "M-096 §8.1.2 b; §2.5.2", null, "k04-depart"),
        Step(22, 5, "Tới đích làn tập: dừng hẳn, N, phanh tay ON", "M-096 §2.5.5; SRS Table 27", null, "k05-finish"),
        Step(23, 1, "Thu 2 chèn bánh, cất vào giỏ chèn trên đèn sau trái", "M-095 §5.2.2; §5.1 v)", null, "chock-off"),
        Step(23, 2, "Lên ghế lái, kiểm tra cần số ở N và phanh tay đã cài", "M-095 §3.1, tr. 3-1", null, "board"),
        Step(23, 3, "Bật công tắc nguồn chính", "M-095 §3.1, tr. 3-1", null, "main-switch"),
        Step(23, 4, "Xoay chìa khoá sang ON, chờ đèn xông tắt", "M-095 §3.1, tr. 3-1", null, "key-on"),
        Step(23, 5, "Giữ chìa ở START đến khi máy nổ (không quá 30 giây), thả về ON", "M-095 §3.1, tr. 3-1 – 3-2", null, "start"),
        Step(23, 6, "Kiểm tra đèn báo và đồng hồ: đèn nhớt, sạc đã tắt", "M-095 §2.4 (tr. 2-8 – 2-10); §3.1", null, "check"),
        // S12-F4D (GĐ5): như phần NỐI của S09-F4D rồi kéo tới ô tập kết; nhánh dolly rỗng không có bước "uld"
        Step(24, 1, "NỐI · Quan sát gương, về R, nhả phanh tay", "M-095 §3.3; ch.7 mục 5", null, "reverse"),
        Step(24, 2, "Lùi chậm tới càng, dừng khi móc sát vòng càng", "M-095 §5.1 b); §8.2.1", null, "approach"),
        Step(24, 3, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", "M-095 §5.1 m); ch.7 mục 3; §5.2.2", null, "leave-cab"),
        Step(24, 4, "Rút chốt, đặt vòng càng vào móc, cắm chốt", "M-095 §3.5; Phụ lục 3 §3.5", null, "hitch"),
        Step(24, 5, "Kiểm tra chốt khoá ULD trên dolly", "M-095 §5.2.2; Phụ lục 3 §3.3", null, "uld"),
        Step(24, 6, "Nhả phanh tay dolly", "M-095 Phụ lục 1 §1.3.5; Phụ lục 3 §3.6", null, "dolly-brake-off"),
        Step(24, 7, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", "M-095 §3.1", null, "board"),
        Step(24, 8, "Kéo dolly tới ô tập kết bãi GSE (vòng cam), dừng, N + phanh tay", "M-095 §3.2; §5.2.2", null, "tow"),
        // S13-F4D (GĐ5): rời xe nâng ULD về điểm chờ; nhánh dolly rỗng không có bước "unload"
        Step(25, 1, "Giữ N + phanh tay, chờ xe nâng lấy ULD khỏi dolly", "M-095 §5.2.2 b mục 4", null, "unload"),
        Step(25, 2, "Chờ nhân viên xi-nhan ra hiệu rời đi", "M-095 §5.2.2 b mục 3; §5.1 n)", null, "wait"),
        Step(25, 3, "Về R, lùi thẳng chậm qua hết đuôi xe nâng (vòng cam phía sau), dừng", "M-095 §8.2.1; ch.7 mục 5", null, "back-out"),
        Step(25, 4, "Vào D, quay đầu phải theo vòng cam, ra ngoài vạch đỏ ≤ 5 km/h", "M-095 §5.2.2 (5 km/h); ch.7 Nghiêm cấm 2", null, "leave"),
        Step(25, 5, "Dừng ở điểm chờ ngoài vạch đỏ, đầu xe hướng ra đường công vụ, N + phanh tay", "M-095 §5.2.2; §3.4", null, "park"),
        // S14-F4D (GĐ5): kéo vào ô để dolly, phần THÁO như S09-F4D, chạy về khung trắng
        Step(26, 1, "Kéo dolly vào ô để dolly (vòng cam), dừng, N + phanh tay", "M-095 §3.2; §8.2.1", null, "tow"),
        Step(26, 2, "THÁO · N, phanh tay, tắt máy; xuống xe, chèn bánh", "M-095 §5.1 j), m); ch.7 mục 3", null, "secure"),
        Step(26, 3, "Cài phanh tay dolly, chèn bánh dolly", "M-095 §5.2.4; Phụ lục 1 §1.3.5", null, "dolly-secure"),
        Step(26, 4, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", "M-095 §3.5; Phụ lục 3 §3.5", null, "unhitch"),
        Step(26, 5, "Cất chèn bánh, lên xe, tiến tách ~2 m, N + phanh tay", "M-095 §3.2; §3.4", null, "pull-away"),
        Step(26, 6, "Chạy về khung trắng cách ô 3 GSE-A 20 m, đầu xe hướng vào ô, N + phanh tay", "M-095 §3.2; §3.4", null, "finish"),
        // S13-F16D (GĐ5): như S09-F16D THÁO nhưng sau kéo tiến — cần ở móc sau, xe tiến (không lùi) ra điểm tổ bay nhìn thấy
        Step(27, 1, "Xác nhận đã dừng và được phép tháo", "M-096 §8.5.3 bước 20–26; SRS §3.12.5", null, "t01-permit"),
        Step(27, 2, "Bơm hạ bánh cần, tháo cần khỏi móc sau", "M-096 §12.5.1; §8.4.1 a", null, "t02-detach-tug"),
        Step(27, 3, "Tiến xe ra điểm tổ bay nhìn thấy", "M-096 §8.5.3 bước 27", null, "t03-move"),
        Step(27, 4, "Mở khoá đầu nối càng mũi, đỡ cần bằng bánh", "M-096 §8.4.1 b–c; §12.5.2", null, "t04-unlock"),
        Step(27, 5, "Rút cần khỏi càng mũi", "M-096 §8.4.1 d; §12.5.2", null, "t05-withdraw"),
        Step(27, 6, "Đưa cần về móc đuôi xe", "M-096 §8.4.2 a–d; §8.5.3 bước 28", null, "t06-stow"),
        Step(27, 7, "Khoá móc đuôi và lắc thử", "M-096 §8.4.2 e–f; §12.5.1", null, "t07-lock"),
        Step(27, 8, "Xác nhận trả lái tàu bay và bàn giao", "M-096 §8.5.3 bước 29–31", null, "t08-handover"),
        // GĐ7 S15 / S17-F4D: phần NỐI như S12-F4D rồi tuyến đường công vụ như S10-F4D ĐI (mã bước = Id bước Unity F4DTrailerRunLesson)
        Step(28, 1, "NỐI · Quan sát gương, về R, nhả phanh tay", "M-095 §3.3; ch.7 mục 5", null, "reverse"),
        Step(28, 2, "Lùi chậm tới càng moóc hàng, dừng khi móc sát vòng càng", "M-095 §5.1 b); §8.2.1", null, "approach"),
        Step(28, 3, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", "M-095 §5.1 m); ch.7 mục 3; §5.2.2", null, "leave-cab"),
        Step(28, 4, "Rút chốt, đặt vòng càng vào móc, cắm chốt", "M-095 §3.5; Phụ lục 3 §3.5", null, "hitch"),
        Step(28, 5, "Kiểm tra hàng trên moóc, nhả phanh tay moóc", "M-095 Phụ lục 1 §1.3.5; §5.2.4", null, "trailer-brake-off"),
        Step(28, 6, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", "M-095 §3.1", null, "board"),
        Step(28, 7, "Vào D, nhả phanh tay, kéo moóc hàng ra khỏi bãi GSE ≤ 10 km/h, vào đường nối", "M-095 §3.2; §5.1 f), j); SRS BR-14", null, "depart"),
        Step(28, 8, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", "M-095 §5.1 e), f)", null, "crossing"),
        Step(28, 9, "Qua chỗ cắt không dừng, chạy trên SVC-1 ≤ 20 km/h trong làn tới stand 20", "M-095 §5.1 e), g); §5.2.2; SRS BR-14", null, "road"),
        Step(28, 10, "Vòng ngoài đầu cánh phải, tới điểm chờ ngoài vạch đỏ phía mũi stand 20; dừng, N + phanh tay", "M-095 §5.2.2; §5.1 h), i)", null, "arrive"),
        Step(30, 1, "NỐI · Quan sát gương, về R, nhả phanh tay", "M-095 §3.3; ch.7 mục 5", null, "reverse"),
        Step(30, 2, "Lùi chậm tới càng moóc GPU, dừng khi móc sát vòng càng", "M-095 §5.1 b); §8.2.1", null, "approach"),
        Step(30, 3, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", "M-095 §5.1 m); ch.7 mục 3; §5.2.2", null, "leave-cab"),
        Step(30, 4, "Rút chốt, đặt vòng càng vào móc, cắm chốt", "M-095 §3.5; Phụ lục 3 §3.5", null, "hitch"),
        Step(30, 5, "Kiểm tra cáp điện GPU đã cuốn gọn, nhả phanh tay moóc GPU", "M-095 Phụ lục 1 §1.3.5; §5.2.4", null, "trailer-brake-off"),
        Step(30, 6, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", "M-095 §3.1", null, "board"),
        Step(30, 7, "Vào D, nhả phanh tay, kéo moóc GPU ra khỏi bãi GSE ≤ 10 km/h, vào đường nối", "M-095 §3.2; §5.1 f), j); SRS BR-14", null, "depart"),
        Step(30, 8, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", "M-095 §5.1 e), f)", null, "crossing"),
        Step(30, 9, "Qua chỗ cắt không dừng, chạy trên SVC-1 ≤ 20 km/h trong làn tới stand 20", "M-095 §5.1 e), g); §5.2.2; SRS BR-14", null, "road"),
        Step(30, 10, "Rẽ trái tới điểm chờ ngoài đầu cánh phải, sau tàu bay; dừng, N + phanh tay", "M-095 §5.2.4; §5.1 h), i)", null, "arrive"),
        // GĐ7 S16-F4D: tuyến về như S10-F4D VỀ, kéo moóc vào ô để moóc, phần THÁO như S14-F4D, chạy về khung trắng
        Step(29, 1, "Vào D, nhả phanh tay, rời ô chờ, vòng ngoài đầu cánh ra đường công vụ", "M-095 §3.2; §5.1 f), j); SRS BR-14", null, "depart"),
        Step(29, 2, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", "M-095 §5.1 e), f)", null, "crossing"),
        Step(29, 3, "Qua chỗ cắt không dừng, vào đường nối về bãi GSE ≤ 10 km/h", "M-095 §5.1 e), g); §5.2.2; SRS BR-14", null, "road"),
        Step(29, 4, "Kéo moóc vào ô để moóc ở bãi GSE (vòng cam), dừng, N + phanh tay", "M-095 §3.2; §8.2.1", null, "drop-tow"),
        Step(29, 5, "THÁO · N, phanh tay, tắt máy; xuống xe, chèn bánh xe", "M-095 §5.1 j), m); ch.7 mục 3", null, "secure"),
        Step(29, 6, "Cài phanh tay moóc hàng, chèn bánh moóc hàng", "M-095 §5.2.4; Phụ lục 1 §1.3.5", null, "trailer-secure"),
        Step(29, 7, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", "M-095 §3.5; Phụ lục 3 §3.5", null, "unhitch"),
        Step(29, 8, "Cất chèn bánh, lên xe, nổ máy, tiến tách ~2 m, N + phanh tay", "M-095 §3.2; §3.4", null, "pull-away"),
        Step(29, 9, "Chạy về khung trắng cách ô 3 GSE-A 20 m, đầu xe hướng vào ô, N + phanh tay", "M-095 §3.2; §3.4", null, "finish"),
        // GĐ7 S18-F4D: phần THÁO moóc GPU cạnh mũi A320, rồi xe chạy không theo tuyến về như S10-F4D VỀ tới khung trắng
        Step(31, 1, "THÁO · Tắt máy; xuống xe, chèn bánh xe", "M-095 §5.1 j), m); ch.7 mục 3", null, "secure"),
        Step(31, 2, "Cài phanh tay moóc GPU, chèn bánh moóc GPU", "M-095 §5.2.4; Phụ lục 1 §1.3.5", null, "trailer-secure"),
        Step(31, 3, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", "M-095 §3.5; Phụ lục 3 §3.5", null, "unhitch"),
        Step(31, 4, "Cất chèn bánh, lên xe, nổ máy, tiến tách ~2 m, N + phanh tay", "M-095 §3.2; §3.4", null, "pull-away"),
        Step(31, 5, "Vào D, rẽ phải ra phía đông (không cắt qua trước mũi tàu bay), vòng ngoài đầu cánh ra đường công vụ", "M-095 §3.2; §5.1 f), j); SRS BR-14", null, "depart"),
        Step(31, 6, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", "M-095 §5.1 e), f)", null, "crossing"),
        Step(31, 7, "Qua chỗ cắt không dừng, vào đường nối về bãi GSE ≤ 10 km/h", "M-095 §5.1 e), g); §5.2.2; SRS BR-14", null, "road"),
        Step(31, 8, "Chạy về khung trắng cách ô 3 GSE-A 20 m, đầu xe hướng vào ô, N + phanh tay", "M-095 §3.2; §3.4", null, "finish"),
    ];

    private static ScenarioObjective Obj(int scenario, int order, string type, string parameters) => new()
    {
        Id = Id(6, scenario * 10 + order),
        ScenarioId = Id(5, scenario),
        ObjectiveOrder = (short)order,
        ObjectiveType = type,
        Parameters = parameters,
    };

    private static ScenarioStep Step(int scenario, int order, string instruction, string? manualReference, string? highlightKey, string checkKey) => new()
    {
        Id = Id(7, scenario * 100 + order),
        ObjectiveId = Id(6, scenario * 10 + 1),
        StepOrder = (short)order,
        Instruction = instruction,
        ManualReference = manualReference,
        HighlightKey = highlightKey,
        Mandatory = true,
        CheckKey = checkKey,
    };
}
