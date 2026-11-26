#!/usr/bin/env bash
# Build bản Web (landing + Portal) từ repo AGVS-Web ngay trên VPS rồi chép vào deploy/web — không cần cài Node lên VPS:
# build chạy trong container node:22 tạm, xong tự xoá. Chạy trong thư mục deploy/:
#   ./build-web.sh            # nhánh develop
#   ./build-web.sh main       # nhánh khác
# Repo Web clone sẵn ở /opt/agvs/AGVS-Web (đổi bằng biến AGVS_WEB_DIR) — xem README §4.
set -euo pipefail
cd "$(dirname "$0")"

WEB_DIR="${AGVS_WEB_DIR:-/opt/agvs/AGVS-Web}"
BRANCH="${1:-develop}"
NODE_IMAGE="node:22-alpine"
# cache npm ngoài container → lần build sau không tải lại toàn bộ gói
NPM_CACHE="${HOME}/.cache/agvs-web-npm"

[ -d "$WEB_DIR/.git" ] || { echo "Chưa có $WEB_DIR — clone repo AGVS-Web trước (README §4)." >&2; exit 1; }

# Bản trên VPS chỉ để build, không ai sửa tay → luôn đưa về đúng bản trên GitHub
git -C "$WEB_DIR" fetch --quiet origin "$BRANCH"
git -C "$WEB_DIR" checkout --quiet -B "$BRANCH" "origin/$BRANCH"
git -C "$WEB_DIR" reset --quiet --hard "origin/$BRANCH"
echo "Build Web: $BRANCH $(git -C "$WEB_DIR" log -1 --format='%h — %s')"

mkdir -p "$NPM_CACHE"
# Portal chạy ở tên miền riêng (agvs-portal): nút "Trang chủ" / tải Launcher trong Portal cần địa chỉ đầy đủ của landing page
SITE_DOMAIN="$(sed -n 's/^SITE_DOMAIN=//p' .env 2>/dev/null | tr -d '\r' | tail -1)"
SITE_URL="${SITE_DOMAIN:+https://$SITE_DOMAIN}"
echo "Landing page: ${SITE_URL:-(cùng tên miền — chưa đặt SITE_DOMAIN trong .env)}"
# chạy bằng user hiện tại để node_modules / dist không thành của root; HUSKY=0 bỏ cài git hook trong container
docker run --rm \
  --user "$(id -u):$(id -g)" \
  -e HOME=/tmp -e HUSKY=0 -e npm_config_cache=/npm-cache -e VITE_SITE_URL="$SITE_URL" \
  -v "$WEB_DIR":/app -v "$NPM_CACHE":/npm-cache \
  -w /app "$NODE_IMAGE" \
  sh -c "npm ci --no-audit --no-fund && npm run build"

[ -f "$WEB_DIR/dist/index.html" ] || { echo "Build không ra dist/index.html — không thay bản đang chạy." >&2; exit 1; }

# nginx gắn thư mục web/ (bind mount) → thay NỘI DUNG, không đổi tên / xoá thư mục (container sẽ mất mount)
mkdir -p web
find web -mindepth 1 -delete
cp -r "$WEB_DIR/dist/." web/
# nén sẵn cho nginx gzip_static (file .gz cạnh file gốc): lần đầu Cloudflare lấy file mới từ VPS chỉ còn ~1/3 dung lượng.
# Ảnh / video / model 3D đã nén sẵn theo định dạng nên bỏ qua; giữ file gốc (-k) cho trình duyệt không nhận gzip.
find web -type f \( -name '*.js' -o -name '*.css' -o -name '*.html' -o -name '*.svg' -o -name '*.json' -o -name '*.webmanifest' \) \
  -size +1k -exec gzip -9 -k -f {} +
echo "Đã cập nhật deploy/web ($(du -sh web | cut -f1)). Mở lại trang (Ctrl + F5) để thấy bản mới."
