#!/usr/bin/env bash
# Kiểm tra deploy/build-web.sh (CI chạy, cần Docker + Linux): dựng một repo "Web" giả có lệnh build tạo dist/index.html,
# chạy script 2 lần (lần 2 có commit mới + file thừa trong web/) → web/ phải đúng bản mới nhất, file cũ bị xoá.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
tmp=$(mktemp -d)


# giữ nguyên deploy/web của máy đang chạy test (nếu có)
[ -d "$here/web" ] && mv "$here/web" "$here/web.test-backup"
restore() { rm -rf "$here/web"; [ -d "$here/web.test-backup" ] && mv "$here/web.test-backup" "$here/web"; true; }
trap 'restore; rm -rf "$tmp"' EXIT

fails=0
check() { if [ "$2" = "$3" ]; then echo "OK   $1"; else echo "FAIL $1 (nhận: '$2', cần: '$3')"; fails=$((fails + 1)); fi; }

# repo nguồn giả (vai trò GitHub) + bản clone trên "VPS"
git init -q -b develop "$tmp/src"
cd "$tmp/src"
git config user.email ci@example.com && git config user.name ci
cat > package.json <<'EOF'
{ "name": "fake-web", "version": "1.0.0", "private": true,
  "scripts": { "build": "node -e \"require('fs').mkdirSync('dist',{recursive:true});require('fs').writeFileSync('dist/index.html',require('fs').readFileSync('version.txt'))\"" } }
EOF
cat > package-lock.json <<'EOF'
{ "name": "fake-web", "version": "1.0.0", "lockfileVersion": 3, "requires": true,
  "packages": { "": { "name": "fake-web", "version": "1.0.0" } } }
EOF
printf 'v1' > version.txt
printf 'node_modules\ndist\n' > .gitignore
git add -A && git commit -qm v1
git clone -q "$tmp/src" "$tmp/web-clone"

echo "== lần 1"
AGVS_WEB_DIR="$tmp/web-clone" bash "$here/build-web.sh" develop
check "web/index.html là bản v1" "$(cat "$here/web/index.html")" "v1"

echo "== lần 2: có commit mới, web/ có file thừa"
printf 'v2' > "$tmp/src/version.txt"
git -C "$tmp/src" commit -qam v2
touch "$here/web/file-cu.txt"
AGVS_WEB_DIR="$tmp/web-clone" bash "$here/build-web.sh" develop
check "web/index.html là bản v2" "$(cat "$here/web/index.html")" "v2"
check "file cũ trong web/ đã bị xoá" "$([ -e "$here/web/file-cu.txt" ] && echo con || echo het)" "het"
check "dist không thành của root" "$(stat -c %u "$tmp/web-clone/dist")" "$(id -u)"

echo "== thiếu repo Web thì báo lỗi, không đụng web/"
if AGVS_WEB_DIR="$tmp/khong-co" bash "$here/build-web.sh" 2>/dev/null; then check "báo lỗi khi thiếu repo" "chạy" "lỗi"; else check "báo lỗi khi thiếu repo" "lỗi" "lỗi"; fi
check "web/ vẫn là v2" "$(cat "$here/web/index.html")" "v2"

[ "$fails" -eq 0 ] && echo "Tất cả kiểm tra qua" || { echo "$fails kiểm tra hỏng"; exit 1; }
