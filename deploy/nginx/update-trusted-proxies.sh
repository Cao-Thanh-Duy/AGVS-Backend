#!/usr/bin/env bash
# Cập nhật danh sách proxy tin cậy (Cloudflare — Hisoft dùng phía trước tên miền) rồi nạp lại nginx.
# Chạy trên VPS trong thư mục deploy/:   ./nginx/update-trusted-proxies.sh [CIDR thêm ...]
#   CIDR thêm: dải proxy khác của Hisoft nếu log nginx cho thấy request đến từ IP ngoài danh sách (README §11).
set -euo pipefail
cd "$(dirname "$0")"

v4=$(curl -fsS --max-time 15 https://www.cloudflare.com/ips-v4)
v6=$(curl -fsS --max-time 15 https://www.cloudflare.com/ips-v6)
cidrs=$(printf '%s\n%s\n' "$v4" "$v6")
for extra in "$@"; do cidrs=$(printf '%s\n%s' "$cidrs" "$extra"); done

# chỉ nhận dòng có dạng CIDR — không ghi rác vào cấu hình nginx nếu trang trả về lạ
valid=$(printf '%s\n' "$cidrs" | grep -E '^[0-9a-fA-F:.]+/[0-9]{1,3}$' || true)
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
