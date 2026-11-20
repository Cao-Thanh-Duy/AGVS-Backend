#!/usr/bin/env bash
# Sao lưu CSDL AGVS mỗi ngày (cron), giữ 14 bản gần nhất. Chạy trên VPS trong thư mục deploy/:
#   crontab -e  →  30 2 * * * cd /opt/agvs/AGVS-Backend/deploy && ./backup.sh >> backups/backup.log 2>&1
set -euo pipefail
# bản sao lưu chứa toàn bộ CSDL (cả hash mật khẩu) → chỉ chủ sở hữu đọc được
umask 077
cd "$(dirname "$0")"
mkdir -p backups
file="backups/agvs_$(date +%Y%m%d_%H%M%S).sql.gz"
docker compose -f docker-compose.prod.yml exec -T postgres pg_dump -U agvs -d agvs --no-owner | gzip > "$file"
ls -1t backups/agvs_*.sql.gz | tail -n +15 | xargs -r rm --
echo "$(date -Is) đã sao lưu $file"
