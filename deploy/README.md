# Triển khai AGVS lên VPS

Hướng dẫn đưa Backend + CSDL + Web Portal lên VPS Hisoft (Ubuntu 24.04, 6 vCPU, 8 GB RAM, 70 GB). Sau khi xong, cả nhóm
dùng chung một CSDL qua một địa chỉ `https://<tên miền>`: Web Portal mở thẳng bằng trình duyệt, Launcher và Unity trỏ
API về `https://<tên miền>/api/v1`.

```
Internet ──443──▶ nginx ──┬── /        → Web Portal (file tĩnh trong deploy/web)
                          └── /api/... → api (ASP.NET, cổng 8080 trong mạng docker) ──▶ postgres
                                                                                   └──▶ seq (log, chỉ 127.0.0.1:8081)
```

Chỉ nginx mở cổng ra Internet. Postgres không mở cổng nào, Seq chỉ nghe ở `127.0.0.1` (xem qua SSH tunnel).

## Các file

| File | Vai trò |
| --- | --- |
| `../Dockerfile` | build image API (.NET 10), không chứa bí mật |
| `docker-compose.prod.yml` | postgres, api, nginx, seq |
| `nginx/agvs.conf.template` | HTTPS, chuyển `/api` vào API, Web là file tĩnh; không giới hạn kích thước tải lên (gói Simulator ~2 GB) |
| `.env.example` | mẫu biến môi trường → chép thành `.env` |
| `backup.sh` | sao lưu CSDL hằng ngày, giữ 14 bản |

Không commit: `deploy/.env`, `deploy/certs/`, `deploy/web/`, `deploy/backups/` (đã có trong `.gitignore`).

## 1. Chuẩn bị VPS (một lần)

SSH vào VPS bằng tài khoản Hisoft cấp:

```bash
# Docker + compose plugin
sudo apt-get update && sudo apt-get install -y ca-certificates curl git
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER      # đăng xuất rồi SSH lại để có quyền docker

# Tường lửa: chỉ SSH, HTTP, HTTPS
sudo ufw allow OpenSSH && sudo ufw allow 80/tcp && sudo ufw allow 443/tcp && sudo ufw enable
```

Ở trang quản lý tên miền của Hisoft: tạo bản ghi **A** cho tên miền (hoặc subdomain) trỏ về IPv4 của VPS. Kiểm tra từ máy
mình: `nslookup <tên miền>` ra đúng IP VPS.

## 2. Lấy code

Repo private nên cần quyền đọc từ VPS. Cách gọn nhất: **deploy key** chỉ đọc.

```bash
ssh-keygen -t ed25519 -f ~/.ssh/agvs_deploy -N ""
cat ~/.ssh/agvs_deploy.pub
# GitHub ▸ AGVS-Backend ▸ Settings ▸ Deploy keys ▸ Add (không tick "Allow write access")

cat >> ~/.ssh/config <<'EOF'
Host github-agvs
  HostName github.com
  IdentityFile ~/.ssh/agvs_deploy
EOF

sudo mkdir -p /opt/agvs && sudo chown $USER /opt/agvs && cd /opt/agvs
git clone -b main git@github-agvs:Cao-Thanh-Duy/AGVS-Backend.git
cd AGVS-Backend/deploy
```

Triển khai từ nhánh `main` (bản demo). Muốn thử bản tích hợp thì `-b develop`.

## 3. Chứng chỉ HTTPS (Hisoft cấp)

Đặt 2 file vào `deploy/certs/`:

```bash
mkdir -p certs
# fullchain.pem = chứng chỉ tên miền + chứng chỉ trung gian (nối nhau trong một file)
# privkey.pem   = khoá riêng
chmod 600 certs/privkey.pem
```

Nếu Hisoft gửi `.crt` + `.ca-bundle`: `cat ten_mien.crt ten_mien.ca-bundle > certs/fullchain.pem`.

## 4. Cấu hình `.env`

```bash
cp .env.example .env
nano .env
```

- `AGVS_DOMAIN`: tên miền, không có `https://`.
- `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY`, `SEQ_ADMIN_PASSWORD`: sinh bằng `openssl rand -base64 48`.
- `BOOTSTRAP_ADMIN_PASSWORD`: mật khẩu tạm của Administrator đầu tiên, ít nhất 8 ký tự, có chữ và số. Đăng nhập lần đầu
  phải đổi mật khẩu (trước khi đổi, mọi API khác trả 403 `PASSWORD_CHANGE_REQUIRED`). Sau khi có admin, biến này để lại
  cũng không tạo thêm ai.
- `SEED_DEMO=true` + `SEED_DEMO_PASSWORD` nếu muốn cả nhóm có sẵn 4 tài khoản `admin`, `manager`, `instructor`,
  `trainee` để thử. Chỉ chạy khi CSDL chưa có tài khoản nào: bật seed demo thì **bỏ trống** `BOOTSTRAP_ADMIN_PASSWORD`
  (seed demo đã tạo `admin`). Đi demo thật thì đổi mật khẩu hoặc vô hiệu các tài khoản này trên W-03.

```bash
chmod 600 .env
```

## 5. Bản build Web Portal

Build trên máy mình (cần Node), rồi chép lên VPS:

```bash
# máy mình, trong AGVS_Web (VITE_API_URL mặc định /api/v1 — đúng vì Web và API cùng tên miền)
npm ci && npm run build
scp -r dist/* <user>@<ip-vps>:/opt/agvs/AGVS-Backend/deploy/web/
```

## 6. Chạy

```bash
cd /opt/agvs/AGVS-Backend/deploy
docker compose -f docker-compose.prod.yml --env-file .env up -d --build
docker compose -f docker-compose.prod.yml logs -f api      # Ctrl+C để thoát xem log
```

Lần đầu API tự chạy migration (10 migration, 28 bảng theo ERD v7.0), tạo Administrator đầu tiên và 29 bài
LEARN / PRACTICE định sẵn. Log phải có:

```
Applying migration '20261116152533_SyncScenarioStepsFromUnity'.
Bootstrap: đã tạo Administrator admin, phải đổi mật khẩu ở lần đăng nhập đầu
Seed nội dung: đã tạo 29 bài định sẵn (LEARN + PRACTICE)
Now listening on: http://[::]:8080
```

Kiểm tra:

```bash
curl https://<tên miền>/api/v1/health          # {"status":"ok",...}
curl -I http://<tên miền>/                     # 301 sang https
```

Mở `https://<tên miền>` → đăng nhập `admin` bằng mật khẩu tạm → đổi mật khẩu → W-03 tạo tài khoản cho nhóm
(hoặc import Excel).

## 7. Cho cả nhóm dùng

| Client | Đặt gì |
| --- | --- |
| Web Portal | mở `https://<tên miền>` |
| Launcher | `AGVS_Laucher/.env.production`: `VITE_API_URL=https://<tên miền>/api/v1`, rồi build lại bộ cài |
| Unity (Editor) | đăng nhập Launcher bản dev trỏ VPS rồi Play, hoặc AGVS ▸ Mạng ▸ Chạy thử bằng tài khoản với địa chỉ API của VPS |
| Bản build Simulator / Launcher | Admin tải lên ở Web W-15; Launcher tự tải về từ `/api/v1/downloads/...` |

Thành viên nào làm task **đổi schema** (thêm migration) vẫn chạy Postgres local (`docker compose up -d postgres` ở gốc
repo). CSDL trên VPS chỉ nhận migration khi code đã merge và Duy triển khai lại, để không ai làm lệch CSDL chung.

## 8. Cập nhật bản mới

```bash
cd /opt/agvs/AGVS-Backend && git pull
cd deploy && ./backup.sh                                          # sao lưu trước khi migrate
docker compose -f docker-compose.prod.yml --env-file .env up -d --build api
```

Web: build lại rồi `scp` đè `deploy/web/` (không cần khởi động lại nginx).

## 9. Sao lưu và khôi phục

```bash
chmod +x backup.sh
crontab -e
# thêm dòng (2 giờ 30 sáng mỗi ngày):
30 2 * * * cd /opt/agvs/AGVS-Backend/deploy && ./backup.sh >> backups/backup.log 2>&1
```

Nên chép thư mục `backups/` về máy khác định kỳ (VPS hỏng là mất cả bản sao lưu).

Khôi phục một bản:

```bash
docker compose -f docker-compose.prod.yml stop api
gunzip -c backups/agvs_YYYYMMDD_HHMMSS.sql.gz | docker compose -f docker-compose.prod.yml exec -T postgres \
  sh -c 'dropdb -U agvs agvs && createdb -U agvs agvs && psql -U agvs -d agvs'
docker compose -f docker-compose.prod.yml start api
```

Gói phát hành (W-15) nằm ở volume `agvs-prod_releases-data`, không có trong bản sao lưu CSDL; tải lại được từ bản build gốc.

## 10. Xem log (Seq)

Từ máy mình mở tunnel rồi vào trình duyệt:

```bash
ssh -L 8081:127.0.0.1:8081 <user>@<ip-vps>
# mở http://localhost:8081, đăng nhập admin / SEQ_ADMIN_PASSWORD
```

## 11. Gặp lỗi

| Hiện tượng | Xem |
| --- | --- |
| `api` khởi động lại liên tục | `docker compose -f docker-compose.prod.yml logs api` — thường là sai `POSTGRES_PASSWORD` hoặc `JWT_SIGNING_KEY` ngắn hơn 32 ký tự |
| nginx không lên | thiếu `certs/fullchain.pem` / `privkey.pem`, hoặc cổng 80/443 đang bị chương trình khác dùng |
| Portal đăng nhập xong vẫn bị đăng xuất | phải mở bằng `https://` đúng tên miền trong `AGVS_DOMAIN` (cookie `agvs_rt` có Secure) |
| Launcher báo lỗi mạng | `VITE_API_URL` của Launcher và CORS: Launcher gửi Origin `http://tauri.localhost` / `tauri://localhost` (đã cho phép sẵn) |
| Đăng nhập báo "Thử quá nhiều lần" | giới hạn 10 lần / phút theo IP người dùng; chờ 1 phút |
