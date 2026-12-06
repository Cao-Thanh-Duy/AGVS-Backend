#!/usr/bin/env bash
# Tự cập nhật VPS khi nhánh main (Backend hoặc Web) có commit mới — Duy 06/12: merge vào main là VPS tự chạy bản mới.
# Không cần mở cổng cho GitHub: VPS tự hỏi GitHub theo lịch cron, có thay đổi mới build lại. Chạy trong thư mục deploy/:
#   ./auto-update.sh                 # kiểm tra một lần (in "không có gì mới" nếu đã đúng bản)
#   crontab -e  →  */3 * * * * cd /opt/agvs/AGVS-Backend/deploy && ./auto-update.sh >> backups/auto-update.log 2>&1
# Biến: AGVS_BRANCH (mặc định main), AGVS_WEB_DIR (mặc định /opt/agvs/AGVS-Web).
# Bản trên VPS chỉ để chạy, không ai sửa tay → luôn đưa về đúng bản trên GitHub (.env, web/, backups/ không bị đụng: đã ignore).
# So với commit đã chạy THÀNH CÔNG lần trước (backups/.deployed-*), không so với HEAD: build lỗi thì lần chạy sau thử lại.
set -euo pipefail

# Toàn bộ thân script nằm trong main(): git reset có thể thay chính file này giữa chừng, bash đã đọc xong hàm nên vẫn chạy đúng
main() {
  cd "$(dirname "$0")"
  local branch="${AGVS_BRANCH:-main}"
  local web_dir="${AGVS_WEB_DIR:-/opt/agvs/AGVS-Web}"
  local repo
  repo="$(git rev-parse --show-toplevel)"
  local compose=(docker compose -f docker-compose.prod.yml --env-file .env)
  mkdir -p backups
  local api_mark="backups/.deployed-api" web_mark="backups/.deployed-web"

  # cron chạy chồng (lần trước build chưa xong) thì bỏ qua lần này
  exec 9>/tmp/agvs-auto-update.lock
  flock -n 9 || { echo "$(date -Is) lần trước còn chạy — bỏ qua"; return 0; }

  git -C "$repo" fetch --quiet origin "$branch"
  local api_new api_done
  api_new="$(git -C "$repo" rev-parse "origin/$branch")"
  api_done="$(cat "$api_mark" 2>/dev/null || true)"

  local web_new="" web_done=""
  if [ -d "$web_dir/.git" ]; then
    git -C "$web_dir" fetch --quiet origin "$branch"
    web_new="$(git -C "$web_dir" rev-parse "origin/$branch")"
    web_done="$(cat "$web_mark" 2>/dev/null || true)"
  fi

  if [ "$api_new" = "$api_done" ] && [ "$web_new" = "$web_done" ]; then
    [ -t 1 ] && echo "Không có gì mới trên $branch."
    return 0
  fi

  if [ "$api_new" != "$api_done" ]; then
    echo "$(date -Is) Backend → $(git -C "$repo" log -1 --format='%h — %s' "origin/$branch")"
    ./backup.sh                                   # sao lưu trước khi migrate
    git -C "$repo" checkout --quiet -B "$branch" "origin/$branch"
    git -C "$repo" reset --quiet --hard "origin/$branch"
    "${compose[@]}" up -d --build
    echo "$api_new" > "$api_mark"
    docker image prune -f >/dev/null              # bỏ image cũ, không để ổ đĩa đầy dần
  fi

  if [ -n "$web_new" ] && [ "$web_new" != "$web_done" ]; then
    echo "$(date -Is) Web → $(git -C "$web_dir" log -1 --format='%h — %s' "origin/$branch")"
    ./build-web.sh "$branch"
    echo "$web_new" > "$web_mark"
  fi
  echo "$(date -Is) cập nhật xong."
}

main "$@"
