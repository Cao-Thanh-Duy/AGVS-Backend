#!/usr/bin/env bash
# Cập nhật danh sách proxy tin cậy (Cloudflare — Hisoft dùng phía trước tên miền) rồi nạp lại nginx.
# Chạy trên VPS trong thư mục deploy/:   ./nginx/update-trusted-proxies.sh [CIDR thêm ...]
#   Luôn giữ các dải trong agvs/trusted-proxies.extra (proxy nội bộ Hisoft). Dải mới lâu dài thì thêm vào file đó (README §11);
#   CIDR truyền ở dòng lệnh chỉ dùng thử, lần chạy sau (cron) sẽ mất.
set -euo pipefail
cd "$(dirname "$0")"

v4=$(curl -fsS --max-time 15 https://www.cloudflare.com/ips-v4)
v6=$(curl -fsS --max-time 15 https://www.cloudflare.com/ips-v6)
cidrs=$(printf '%s\n%s\n' "$v4" "$v6")
# dải proxy riêng của Hisoft (file trong repo) — luôn giữ, kể cả khi cron chạy không tham số
extras=$(sed -e 's/#.*//' -e 's/[[:space:]]//g' agvs/trusted-proxies.extra 2>/dev/null | grep . || true)
cidrs=$(printf '%s\n%s' "$cidrs" "$extras")
for extra in "$@"; do cidrs=$(printf '%s\n%s' "$cidrs" "$extra"); done

# chỉ nhận dòng có dạng CIDR — không ghi rác vào cấu hình nginx nếu trang trả về lạ; bỏ dòng trùng
valid=$(printf '%s\n' "$cidrs" | grep -E '^[0-9a-fA-F:.]+/[0-9]{1,3}$' | awk '!seen[$0]++' || true)
[ "$(printf '%s\n' "$valid" | grep -c .)" -ge 10 ] || { echo "Danh sách IP lạ, không cập nhật" >&2; exit 1; }

{
  echo "# Dải IP proxy tin cậy (Cloudflare — Hisoft dùng phía trước tên miền). Sinh bằng ../update-trusted-proxies.sh, không sửa tay."
  printf '%s\n' "$valid" | sed 's/.*/set_real_ip_from &;/'
} > agvs/trusted-proxies.conf
{
  echo "# Dải IP proxy tin cậy, dạng geo (cùng danh sách với trusted-proxies.conf). Sinh bằng ../update-trusted-proxies.sh."
  printf '%s\n' "$valid" | sed 's/.*/& 1;/'
} > agvs/trusted-proxies.geo

cd ..
docker compose -f docker-compose.prod.yml exec nginx nginx -t
docker compose -f docker-compose.prod.yml exec nginx nginx -s reload
echo "Đã cập nhật $(printf '%s\n' "$valid" | grep -c .) dải IP và nạp lại nginx"
