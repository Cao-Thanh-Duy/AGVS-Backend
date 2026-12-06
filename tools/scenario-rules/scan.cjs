// Rà loại lỗi mà bài học Unity thật sự ghi, theo kịch bản — đối chiếu với src/AGVS.DAL/Postgres/ReferenceData.ScenarioRules.cs.
// Cách dùng (từ thư mục AGVS-Backend, repo Unity đặt cạnh):
//   node tools/scenario-rules/scan.cjs ../AGVS-Simulation/AGVS-Simulation-Unity/Assets/_AGVS/Scripts/Runtime
// In mỗi kịch bản một dòng: loại lỗi Unity ghi. COLLISION ghi ở mức Nghiêm trọng được chấm thành COLLISION_CRITICAL (LessonPractice),
// nên COLLISION chỉ vào bảng khi bài học có va chạm mức thường. Chia bắt buộc / tuỳ chọn / theo điều kiện do người duyệt (bảng C#).
const fs = require('fs');
const path = require('path');
const root = process.argv[2];
if (!root) throw new Error('Thiếu đường dẫn Scripts/Runtime của Unity');

const KEYS = {
  Collision: 'COLLISION', CollisionCritical: 'COLLISION_CRITICAL', Overspeed: 'OVERSPEED', OffRoute: 'OFF_ROUTE',
  StepOrder: 'STEP_ORDER', StepMissing: 'STEP_MISSING', StopPosition: 'STOP_POSITION', ParkingBrake: 'PARKING_BRAKE',
  TowAngle: 'TOW_ANGLE', ChainUnstable: 'CHAIN_UNSTABLE', SignalIgnored: 'SIGNAL_IGNORED', DefectNotReported: 'DEFECT_NOT_REPORTED',
  Lights: 'LIGHTS',
};
const RAW = Object.values(KEYS);

function keysIn(file) {
  const src = fs.readFileSync(path.join(root, file), 'utf8');
  const found = new Set();
  for (const m of src.matchAll(/Mistake(?:Types|Codes)\.([A-Za-z]+)/g)) if (KEYS[m[1]]) found.add(KEYS[m[1]]);
  for (const k of RAW) if (src.includes(`"${k}"`)) found.add(k);
  // va chạm ghi mức Nghiêm trọng = va chạm tàu bay / người (LessonPractice đổi sang COLLISION_CRITICAL)
  if (/Collision[^;\n]*MistakeSeverity\.Critical|MistakeSeverity\.Critical[^;\n]*Collision/.test(src)) found.add('COLLISION_CRITICAL');
  return found;
}

// kịch bản → lớp bài học (bài chính + bản 2) và nguồn lỗi dùng chung
const S = 'Scenarios/';
const map = {
  'S01-F4D-KiemTraXe': [S + 'F4DVehicleCheckLesson.cs'],
  'S02-F4D-KhoiDong': [S + 'F4DEngineStartLesson.cs'],
  'S03-F4D-TienLuiLai': [S + 'F4DBasicDriveLesson.cs', S + 'F4DDriveLesson.cs'],
  'S04-F4D-DungDoTatMay': [S + 'F4DParkingLesson.cs', S + 'F4DDriveLesson.cs'],
  'S05-F4D-DollyXeNangULD': [S + 'F4DUldApproachLesson.cs', 'Training/Towing/DollyTowSession.cs'],
  'S06-F4D-XeHangBangChuyen': [S + 'F4DBeltLoaderLesson.cs', 'Training/Towing/DollyTowSession.cs'],
  'S07-F4D-RoMoocGPU': [S + 'F4DGpuLesson.cs', S + 'F4DDriveLesson.cs', 'Training/Towing/DollyTowSession.cs'],
  'S08-F4D-LuiDollyVaoO': [S + 'F4DReverseBayLesson.cs', 'Training/Towing/DollyTowSession.cs'],
  'S09-F4D-NoiThaoRoMooc': [S + 'F4DCoupleUncoupleLesson.cs', 'Training/Towing/DollyTowSession.cs'],
  'S10-F4D-KeoDuongCongVu': [S + 'F4DServiceRoadLesson.cs', 'Training/Towing/DollyTowSession.cs'],
  'S01-F16D-KiemTraXeVaCan': [S + 'F16DInspectionLesson.cs', S + 'F16DVehicleCheckLesson.cs'],
  'S02-F16D-KhoiDong': [S + 'F16DEngineStartLesson.cs'],
  'S03-F16D-TienLuiCheDoLai': [S + 'F16DDrivingLesson.cs', S + 'F16DBasicDriveLesson.cs', S + 'F16DCourseLessonBase.cs'],
  'S04-F16D-DungDoTatMay': [S + 'F16DParkingLesson.cs', S + 'F16DCourseParkingLesson.cs', S + 'F16DCourseLessonBase.cs'],
  'S05-F16D-ChayKemCan': [S + 'F16DTowRouteLesson.cs'],
  'S06-F16D-TiepCanNoiCan': [S + 'F16DCouplingLesson.cs'],
  'S07-F16D-PushbackA320': [S + 'F16DTowLesson.cs'],
  'S08-F16D-KeoTienA320': [S + 'F16DTowLesson.cs'],
  'S09-F16D-LapThaoCan': [S + 'F16DTowbarLesson.cs'],
};
for (const [code, files] of Object.entries(map)) {
  const all = new Set();
  for (const f of files) for (const k of keysIn(f)) all.add(k);
  console.log(code.padEnd(26), [...all].sort().join(' '));
}
console.log('Ghi chú: LIGHTS khi đêm / mưa / sương do bộ điều khiển cảnh ghi (TowLearnController, LessonHeadlightRule), EMERGENCY_TIMEOUT do bài tập có sự cố.');
