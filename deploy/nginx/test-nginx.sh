#!/usr/bin/env bash
# Kiểm tra cấu hình nginx triển khai (CI chạy; máy có Docker chạy tay được): dựng nginx thật với API giả rồi gửi request
# như Internet / proxy Hisoft. Mỗi kiểm tra in OK hoặc FAIL, có FAIL thì thoát mã 1.
set -euo pipefail
cd "$(dirname "$0")"
here=$(pwd)
img=nginx:1.27-alpine
net=agvs-nginx-test
tmp=$(mktemp -d)
fails=0

cleanup() {
  docker rm -f agvs-test-api agvs-test-nginx >/dev/null 2>&1 || true
  docker network rm "$net" >/dev/null 2>&1 || true
  rm -rf "$tmp"
}
trap cleanup EXIT
cleanup
tmp=$(mktemp -d)

# Docker Desktop trên Windows (Git Bash) cần đường dẫn dạng C:/…; Linux giữ nguyên
hp() { if command -v cygpath >/dev/null 2>&1; then cygpath -m "$1"; else printf '%s' "$1"; fi; }
# chỉ lệnh docker bỏ đổi đường dẫn của Git Bash (curl vẫn cần /dev/null được đổi)
docker() { MSYS_NO_PATHCONV=1 command docker "$@"; }

ok()   { echo "OK   $1"; }
fail() { echo "FAIL $1"; fails=$((fails + 1)); }
expect() { # mô tả, giá trị thật, giá trị mong đợi
  if [ "$2" = "$3" ]; then ok "$1"; else fail "$1 (nhận: '$2', cần: '$3')"; fi
}
contains() { # mô tả, chuỗi, chuỗi con
  case "$2" in *"$3"*) ok "$1" ;; *) fail "$1 (không có '$3' trong: $2)" ;; esac
}
lacks() {
  case "$2" in *"$3"*) fail "$1 (có '$3')" ;; *) ok "$1" ;; esac
}

# API giả: trả lại đường dẫn và header Backend nhận được
cat > "$tmp/api.conf" <<'EOF'
server {
  listen 8080;
  client_max_body_size 0;
  location / {
    default_type text/plain;
    return 200 "API $request_uri xff=$http_x_forwarded_for proto=$http_x_forwarded_proto\n";
  }
}
EOF
mkdir -p "$tmp/web"
echo "PORTAL" > "$tmp/web/index.html"
# file tĩnh cho kiểm tra nén: app.js chưa nén sẵn (nginx nén lúc gửi), pre.css có bản .gz nén sẵn KHÁC nội dung gốc
# — nhận được chữ của bản .gz là chứng tỏ gzip_static dùng file nén sẵn
mkdir -p "$tmp/web/assets"
for _ in $(seq 1 200); do echo "export const agvs = 'nén thử file tĩnh của AGVS';"; done > "$tmp/web/assets/app.js"
for _ in $(seq 1 100); do echo ".agvs { color: #000; }"; done > "$tmp/web/assets/pre.css"
echo "PRECOMPRESSED" | gzip -9 > "$tmp/web/assets/pre.css.gz"

# danh sách proxy tin cậy cho lượt "đi qua proxy": mạng docker của test được coi là proxy Hisoft
mkdir -p "$tmp/trusted"
cp agvs/*.conf "$tmp/trusted/"
for c in 10.0.0.0/8 172.16.0.0/12 192.168.0.0/16; do echo "set_real_ip_from $c;"; done > "$tmp/trusted/trusted-proxies.conf"
for c in 10.0.0.0/8 172.16.0.0/12 192.168.0.0/16; do echo "$c 1;"; done > "$tmp/trusted/trusted-proxies.geo"

docker network create "$net" >/dev/null
docker run -d --name agvs-test-api --network "$net" --network-alias api \
  -v "$(hp "$tmp/api.conf"):/etc/nginx/conf.d/default.conf:ro" "$img" >/dev/null

start_nginx() { # PROXY_ONLY, thư mục agvs/
  docker rm -f agvs-test-nginx >/dev/null 2>&1 || true
  docker run -d --name agvs-test-nginx --network "$net" \
    -p 127.0.0.1:18080:80 -p 127.0.0.1:18088:8088 \
    -e API_DOMAIN=agvs-api.hisoft.vn -e PORTAL_DOMAIN=agvs-portal.hisoft.vn \
    -e SITE_DOMAIN=agvs.hisoft.vn -e LAUNCHER_DOMAIN=agvs-launcher.hisoft.vn -e PROXY_ONLY="$1" \
    -v "$(hp "$here/agvs.conf.template"):/etc/nginx/templates/default.conf.template:ro" \
    -v "$(hp "$2"):/etc/nginx/agvs:ro" -v "$(hp "$tmp/web"):/srv/web:ro" "$img" >/dev/null
  for _ in $(seq 1 30); do
    curl -s -o /dev/null http://127.0.0.1:18088/ && return 0
    sleep 1
  done
  docker logs agvs-test-nginx
  echo "nginx không khởi động được"; exit 1
}

get() { # host, đường dẫn, [cổng], [tham số curl thêm...] → mã HTTP (000 = bị cắt kết nối)
  local host=$1 path=$2 port=${3:-18080}; shift 3 || shift $#
  curl -s -o /dev/null -w '%{http_code}' -m 10 -H "Host: $host" "$@" "http://127.0.0.1:$port$path" || true
}
body() {
  local host=$1 path=$2 port=${3:-18080}; shift 3 || shift $#
  curl -s -m 10 -H "Host: $host" "$@" "http://127.0.0.1:$port$path" || true
}

echo "== cú pháp"
docker run --rm --network "$net" -e API_DOMAIN=a -e PORTAL_DOMAIN=b -e SITE_DOMAIN=c -e LAUNCHER_DOMAIN=d -e PROXY_ONLY=on \
  -v "$(hp "$here/agvs.conf.template"):/etc/nginx/templates/default.conf.template:ro" -v "$(hp "$here/agvs"):/etc/nginx/agvs:ro" \
  "$img" nginx -t >/dev/null 2>&1 && ok "nginx -t" || fail "nginx -t"

echo "== PROXY_ONLY=on, request gọi thẳng VPS (không qua proxy)"
start_nginx on "$here/agvs"
expect "API bị cắt kết nối" "$(get agvs-api.hisoft.vn /api/v1/health)" "000"
expect "Portal bị cắt kết nối" "$(get agvs-portal.hisoft.vn /)" "000"
expect "giả header CF-Connecting-IP vẫn bị cắt" "$(get agvs-api.hisoft.vn /api/v1/health 18080 -H 'CF-Connecting-IP: 104.16.0.1')" "000"
expect "gọi bằng IP / tên lạ bị cắt" "$(get 203.0.113.10 /)" "000"
expect "cửa quản trị 8088 vẫn dùng được" "$(get localhost:8080 /api/v1/health 18088)" "200"

echo "== PROXY_ONLY=on, request đi qua proxy tin cậy"
start_nginx on "$tmp/trusted"
r=$(body agvs-api.hisoft.vn /api/v1/health 18080 -H 'CF-Connecting-IP: 203.0.113.7')
contains "API chuyển vào Backend" "$r" "API /api/v1/health"
contains "Backend nhận IP người dùng thật" "$r" "xff=203.0.113.7 "
contains "Backend biết người dùng dùng https" "$r" "proto=https"
expect "API không lộ /openapi" "$(get agvs-api.hisoft.vn /openapi/v1.json)" "404"
expect "API không phục vụ đường lạ" "$(get agvs-api.hisoft.vn /)" "404"
expect "Portal trả trang web" "$(body agvs-portal.hisoft.vn /dashboard)" "PORTAL"
contains "Portal chuyển /api vào Backend" "$(body agvs-portal.hisoft.vn /api/v1/me)" "API /api/v1/me"
location() { curl -s -D - -o /dev/null -m 10 -H "Host: $1" "http://127.0.0.1:18080$2" | tr -d '\r' | sed -n 's/^[Ll]ocation: //p'; }
expect "agvs.hisoft.vn mở landing page" "$(body agvs.hisoft.vn /)" "PORTAL"
contains "agvs.hisoft.vn chuyển /api vào Backend" "$(body agvs.hisoft.vn /api/v1/health)" "API /api/v1/health"
expect "agvs-portal / vào thẳng /portal (đường dẫn tương đối, không xuống http)" "$(location agvs-portal.hisoft.vn /)" "/portal"
expect "agvs-portal /portal trả Web" "$(body agvs-portal.hisoft.vn /portal)" "PORTAL"
expect "agvs-portal /login trả Web" "$(body agvs-portal.hisoft.vn /login)" "PORTAL"
expect "agvs /portal chuyển sang agvs-portal (giữ đường dẫn)" "$(location agvs.hisoft.vn /portal/users?page=2)" "https://agvs-portal.hisoft.vn/portal/users?page=2"
expect "agvs /login chuyển sang agvs-portal" "$(location agvs.hisoft.vn /login)" "https://agvs-portal.hisoft.vn/login"
expect "agvs /portal là 301" "$(get agvs.hisoft.vn /portal)" "301"
expect "agvs không chuyển đường giống tên (/portalx)" "$(body agvs.hisoft.vn /portalx)" "PORTAL"
expect "agvs-launcher chuyển tới phần tải Launcher" "$(location agvs-launcher.hisoft.vn /)" "https://agvs.hisoft.vn/#tai-launcher"
headers=$(curl -s -D - -o /dev/null -m 10 -H 'Host: agvs.hisoft.vn' http://127.0.0.1:18080/index.html || true)
contains "index.html không cache" "$headers" "Cache-Control: no-cache"
contains "index.html vẫn có header bảo mật" "$headers" "X-Frame-Options: DENY"
lacks "chuyển hướng thư mục không xuống http" "$(location agvs.hisoft.vn /assets)" "http://"
expect "tên miền lạ vẫn bị cắt" "$(get evil.example.com /)" "000"
headers=$(curl -s -D - -o /dev/null -m 10 -H 'Host: agvs-portal.hisoft.vn' http://127.0.0.1:18080/ || true)
contains "header chặn nhúng iframe" "$headers" "X-Frame-Options: DENY"
contains "header nosniff" "$headers" "X-Content-Type-Options: nosniff"
lacks "không lộ phiên bản nginx" "$headers" "nginx/"
headers=$(curl -s -D - -o /dev/null -m 10 -H 'Host: agvs-portal.hisoft.vn' http://127.0.0.1:18080/assets/x.js || true)
contains "file /assets vẫn có header bảo mật" "$headers" "X-Frame-Options: DENY"
headers=$(curl -s -D - -o /dev/null -m 10 -H 'Host: agvs-portal.hisoft.vn' -H 'Accept-Encoding: gzip' http://127.0.0.1:18080/assets/app.js || true)
contains "file JS được nén gzip" "$headers" "Content-Encoding: gzip"
contains "nén kèm Vary: Accept-Encoding (Cloudflare giữ riêng bản nén / không nén)" "$headers" "Vary: Accept-Encoding"
contains "file nén vẫn có header bảo mật" "$headers" "X-Frame-Options: DENY"
headers=$(curl -s -D - -o /dev/null -m 10 -H 'Host: agvs-portal.hisoft.vn' http://127.0.0.1:18080/assets/app.js || true)
lacks "trình duyệt không nhận gzip thì gửi bản gốc" "$headers" "Content-Encoding"
expect "file nén sẵn (.gz) được dùng" "$(body agvs-portal.hisoft.vn /assets/pre.css 18080 --compressed)" "PRECOMPRESSED"
long=$(printf 'a%.0s' $(seq 1 1500))
headers=$(curl -s -D - -o /dev/null -m 10 -H 'Host: agvs-api.hisoft.vn' -H 'Accept-Encoding: gzip' "http://127.0.0.1:18080/api/v1/x?q=$long" || true)
lacks "phản hồi API không nén (token trong JSON — tránh BREACH)" "$headers" "Content-Encoding"

head -c $((101 * 1024 * 1024)) /dev/zero > "$tmp/big.bin"
expect "tải lên > 100 MB qua tên miền bị chặn" \
  "$(get agvs-api.hisoft.vn /api/v1/client-releases 18080 -X POST --data-binary "@$tmp/big.bin")" "413"
expect "tải lên > 100 MB qua cửa quản trị được" \
  "$(get localhost:8080 /api/v1/client-releases 18088 -X POST --data-binary "@$tmp/big.bin")" "200"

echo "== PROXY_ONLY=off (dò lỗi), request không qua proxy"
start_nginx off "$here/agvs"
r=$(body agvs-api.hisoft.vn /api/v1/health 18080 -H 'CF-Connecting-IP: 203.0.113.7')
contains "API trả lời" "$r" "API /api/v1/health"
lacks "IP giả từ nguồn không tin cậy bị bỏ" "$r" "203.0.113.7"
expect "gọi bằng IP vẫn bị cắt" "$(get 203.0.113.10 /)" "000"

echo "== cửa quản trị"
r=$(body localhost:8080 /openapi/v1.json 18088)
contains "/openapi chỉ có ở cửa quản trị" "$r" "API /openapi/v1.json"
contains "cửa quản trị báo http cho Backend" "$r" "proto=http"
expect "Portal ở cửa quản trị" "$(body localhost:8080 / 18088)" "PORTAL"

echo
if [ "$fails" -gt 0 ]; then echo "$fails kiểm tra hỏng"; exit 1; fi
echo "Tất cả kiểm tra qua"
