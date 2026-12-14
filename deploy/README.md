# Triển khai AGVS lên VPS

Hướng dẫn đưa Backend + CSDL + Web Portal lên VPS Hisoft (Ubuntu 24.04, 6 vCPU, 8 GB RAM, 70 GB).

Hisoft giữ tên miền và HTTPS: request tới 4 tên miền đi qua proxy của Hisoft rồi được chuyển về **cổng 80 của VPS (HTTP
thường)**. Trên VPS không cần chứng chỉ; nginx nghe cổng 80 và tách theo tên miền.

```
Người dùng ─https─▶ proxy Hisoft ─http:80─▶ nginx ─┬─ agvs-api.hisoft.vn      → api (Launcher, Unity)
                    (giữ chứng chỉ)                ├─ agvs.hisoft.vn          → Landing page + /api → api; /portal, /login → agvs-portal
                                                   ├─ agvs-portal.hisoft.vn   → cùng bản Web, "/" vào thẳng /portal
                                                   └─ agvs-launcher.hisoft.vn → chuyển tới phần tải Launcher của landing
                    SSH tunnel ─▶ 127.0.0.1:8088 ─▶ nginx (cửa quản trị: tải gói > 100 MB, /openapi)
api ──▶ postgres (không mở cổng)      api ──▶ seq (log, chỉ 127.0.0.1:8081)
```

| Client | Dùng địa chỉ |
| --- | --- |
| Landing page | `https://agvs.hisoft.vn` |
| Web Portal | `https://agvs-portal.hisoft.vn` (chỉ nội bộ; landing không có nút vào Portal) |
| Launcher | `VITE_API_URL=https://agvs-api.hisoft.vn/api/v1` |
| Unity (Editor) | AGVS ▸ Mạng ▸ Chọn máy chủ Backend… ▸ VPS ▸ `https://agvs-api.hisoft.vn/api/v1` |

Landing và Portal là cùng một bản build AGVS_Web nhưng tách tên miền (Duy 26/11): landing không có nút vào Portal, mở
`agvs.hisoft.vn/portal…` hoặc `/login` thì chuyển 301 sang `agvs-portal.hisoft.vn` (giữ đường dẫn). Nút "Trang chủ" trong
Portal về `https://<SITE_DOMAIN>` — `build-web.sh` đọc `SITE_DOMAIN` trong `.env` và build với `VITE_SITE_URL`, nên đổi tên
miền thì build lại Web. Mỗi tên miền gọi API qua `/api` của chính nó vì cookie đăng nhập `agvs_rt` là `SameSite=Strict`.
nginx nén file tĩnh (JS, CSS, HTML, SVG): `build-web.sh` nén sẵn bản `.gz` cạnh file gốc (`gzip_static`), JS chính 472 KB → 153 KB
nên lần đầu Cloudflare lấy file mới từ VPS sau mỗi lần build Web nhanh hơn ~3 lần. JSON của API không nén (có token — tránh BREACH). `index.html` không cache nên triển khai bản Web mới là người dùng thấy ngay.

## Bảo mật đã có sẵn

- Chỉ cổng 80 của nginx mở ra Internet. Postgres không mở cổng; API chỉ trong mạng docker; cửa quản trị 8088 và Seq 8081
  chỉ nghe ở `127.0.0.1` của VPS.
- `PROXY_ONLY=on`: request gọi thẳng IP VPS (không qua proxy Hisoft) bị cắt kết nối. Danh sách proxy tin cậy ở
  `nginx/agvs/trusted-proxies.*` (dải IP Cloudflare — Hisoft dùng phía trước tên miền).
- IP người dùng thật lấy từ header `CF-Connecting-IP` **chỉ khi** request đến từ proxy tin cậy, nên không ai giả IP để lách
  giới hạn đăng nhập theo IP (`RateLimit__LoginPerMinute`, mặc định 60 lần / phút; đổi vé Unity `RateLimit__TicketPerMinute`, mặc định 120).
- Tên miền lạ hoặc gọi bằng IP: cắt kết nối. `/openapi` chỉ có ở cửa quản trị. Ẩn phiên bản nginx.
- Header bảo mật (HSTS, nosniff, chặn nhúng iframe, Referrer-Policy, Permissions-Policy). Giới hạn 50 request / giây / IP cho
  `/api` (dồn được 200).
- Bản sao lưu CSDL chỉ chủ sở hữu đọc được (`umask 077`). `.env` để `chmod 600`.

**Lưu ý:** cổng docker mở không đi qua `ufw`, nên `ufw` không chặn được cổng 80. Việc giới hạn ai gọi được cổng 80 do nginx
làm (`PROXY_ONLY`).

## Các file

| File | Vai trò |
| --- | --- |
| `../Dockerfile` | build image API (.NET 10), chạy bằng user không phải root, không chứa bí mật |
| `docker-compose.prod.yml` | postgres, api, nginx, seq |
| `nginx/agvs.conf.template` | 4 tên miền ở cổng 80, cửa quản trị 8088 |
| `nginx/agvs/` | header bảo mật, cấu hình chuyển `/api`, danh sách proxy tin cậy |
| `nginx/update-trusted-proxies.sh` | cập nhật danh sách proxy tin cậy rồi nạp lại nginx |
| `.env.example` | mẫu biến môi trường → chép thành `.env` |
| `backup.sh` | sao lưu CSDL hằng ngày, giữ 14 bản |
| `build-web.sh` | lấy code AGVS-Web, build trong container node:22, thay `deploy/web` (§4) |
| `auto-update.sh` | cron 3 phút: `main` của Backend / Web có commit mới thì sao lưu, build lại, chạy bản mới (§9) |

Không commit: `deploy/.env`, `deploy/web/`, `deploy/backups/` (đã có trong `.gitignore`).

## 1. Chuẩn bị và siết bảo mật VPS (một lần)

SSH vào VPS bằng tài khoản Hisoft cấp. Nếu Hisoft cấp `root`, tạo tài khoản riêng trước:

```bash
adduser agvs && usermod -aG sudo agvs       # rồi SSH lại bằng agvs
```

Đăng nhập SSH bằng khoá thay mật khẩu. Trên **máy mình** (Windows PowerShell hoặc Git Bash):

```bash
ssh-keygen -t ed25519                         # Enter cho mặc định, nên đặt passphrase
ssh-copy-id agvs@<IP VPS>                     # Windows không có ssh-copy-id: chép nội dung ~/.ssh/id_ed25519.pub
                                              # vào ~/.ssh/authorized_keys trên VPS
```

Thử `ssh agvs@<IP VPS>` vào được **không hỏi mật khẩu** rồi mới tắt đăng nhập mật khẩu (tắt trước là tự khoá mình ngoài):

```bash
sudo tee /etc/ssh/sshd_config.d/10-agvs.conf >/dev/null <<'EOF'
PasswordAuthentication no
PermitRootLogin no
KbdInteractiveAuthentication no
EOF
sudo systemctl restart ssh
```

Cài Docker, tường lửa, tự cập nhật bản vá bảo mật, chặn dò mật khẩu SSH:

```bash
sudo apt-get update && sudo apt-get install -y ca-certificates curl git unattended-upgrades fail2ban
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER                 # thoát SSH rồi vào lại để có quyền docker
sudo dpkg-reconfigure -plow unattended-upgrades   # chọn Yes
sudo ufw allow OpenSSH && sudo ufw allow 80/tcp && sudo ufw enable
```

Không mở cổng 443, 5432, 8080, 8081, 8088.

## 2. Lấy code

Repo private nên dùng **deploy key** chỉ đọc:

```bash
ssh-keygen -t ed25519 -f ~/.ssh/agvs_deploy -N ""
cat ~/.ssh/agvs_deploy.pub
# GitHub ▸ AGVS-Backend ▸ Settings ▸ Deploy keys ▸ Add (KHÔNG tick "Allow write access")

cat >> ~/.ssh/config <<'EOF'
Host github-agvs
  HostName github.com
  IdentityFile ~/.ssh/agvs_deploy
EOF

sudo mkdir -p /opt/agvs && sudo chown $USER /opt/agvs && cd /opt/agvs
git clone -b main git@github-agvs:Cao-Thanh-Duy/AGVS-Backend.git
cd AGVS-Backend/deploy && mkdir -p web
```

Tạm triển khai từ `develop`; khi `main` đã nhận bản phát hành thì đổi sang `main`. Thư mục `web` để trống cũng được (Portal
trống cho tới bước 4).

## 3. Cấu hình `.env`

```bash
cp .env.example .env && chmod 600 .env && nano .env
```

- 4 tên miền đã điền sẵn theo Hisoft; `PROXY_ONLY=on`.
- `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY`, `SEQ_ADMIN_PASSWORD`: **mỗi biến một chuỗi riêng**, sinh bằng
  `openssl rand -base64 48`.
- Administrator đầu tiên: đặt `BOOTSTRAP_ADMIN_PASSWORD` (≥ 8 ký tự, có chữ và số). Đăng nhập lần đầu phải đổi mật khẩu.
- `SEED_DEMO=true` + `SEED_DEMO_PASSWORD` mạnh: tạo 5 tài khoản nhóm `AGVS.Admin` (Admin), `AGVS.CT-Duy` (Training Manager),
  `AGVS.TM-Hoang` (Instructor), `AGVS.NQ-Lanh`, `AGVS.HNT-An` (Trainee) — danh sách + email ở `DemoTeam` (`Modules/Seed/DevSeedService.cs`),
  khi đó **bỏ trống** `BOOTSTRAP_ADMIN_PASSWORD`. `SEED_DEMO_DATA=true` (mặc định) thêm dữ liệu demo giống hệ thống thật
  (`DemoDataService`): ~60 học viên, 3 giảng viên, 2 Training Manager, 5 lớp, bài giao, bài tự soạn đủ trạng thái, ~600 phiên tập
  6 tuần có đường chạy, nhận xét, nhật ký. Chỉ chạy ở lần khởi động đầu với CSDL trống. Đăng nhập không phân biệt hoa thường
  (`agvs.ct-duy` cũng vào). Bàn giao thật thì tắt và làm lại CSDL (§9 "Làm lại dữ liệu demo").

## 4. Bản Web (landing + Portal)

VPS tự lấy code repo **AGVS-Web** và build — không cần cài Node (build chạy trong container `node:22` tạm), không chép từ máy
ai. Làm một lần:

```bash
# 1. Deploy key chỉ đọc cho repo Web (GitHub không cho dùng chung deploy key giữa 2 repo)
ssh-keygen -t ed25519 -f ~/.ssh/agvs_web_deploy -N "" -C "vps-hisoft-agvs-web"
cat ~/.ssh/agvs_web_deploy.pub
# GitHub ▸ AGVS-Web ▸ Settings ▸ Deploy keys ▸ Add (KHÔNG tick "Allow write access")

printf 'Host github-agvs-web\n  HostName github.com\n  User git\n  IdentityFile ~/.ssh/agvs_web_deploy\n  IdentitiesOnly yes\n' >> ~/.ssh/config
ssh -T github-agvs-web            # "Hi Cao-Thanh-Duy/AGVS-Web! You've successfully authenticated…"

# 2. Clone cạnh repo Backend
cd /opt/agvs && git clone -b main github-agvs-web:Cao-Thanh-Duy/AGVS-Web.git
```

Build và đưa lên (lần đầu và mỗi lần Web có bản mới):

```bash
cd /opt/agvs/AGVS-Backend/deploy
./build-web.sh main       # VPS chạy bản main (bản demo); ./build-web.sh develop để thử bản tích hợp
```

Script đưa `/opt/agvs/AGVS-Web` về đúng bản trên GitHub (bản trên VPS không ai sửa tay), `npm ci && npm run build` trong
container, build hỏng thì giữ nguyên bản đang chạy, xong thì thay nội dung `deploy/web`. nginx đọc thẳng thư mục này, không cần
khởi động lại. Lần đầu tải gói npm mất vài phút, các lần sau dùng cache `~/.cache/agvs-web-npm`.

## 5. Chạy

```bash
cd /opt/agvs/AGVS-Backend/deploy
docker compose -f docker-compose.prod.yml --env-file .env up -d --build
docker compose -f docker-compose.prod.yml logs -f api      # Ctrl+C để thoát xem log
```

Lần đầu API tự chạy migration, tạo Administrator đầu tiên và 29 bài LEARN / PRACTICE định sẵn. Log phải có:

```
Seed nội dung: đã tạo 29 bài định sẵn (LEARN + PRACTICE)
Now listening on: http://[::]:8080
```

## 6. Kiểm tra

Trên VPS (qua cửa quản trị):

```bash
curl http://127.0.0.1:8088/api/v1/health                  # {"status":"ok",...}
```

Trên máy mình:

```bash
curl https://agvs-api.hisoft.vn/api/v1/health             # {"status":"ok",...}
curl -I https://agvs-portal.hisoft.vn/                    # 302 → /portal
curl -I https://agvs.hisoft.vn/portal                     # 301 → https://agvs-portal.hisoft.vn/portal
curl -m 5 http://<IP VPS>/api/v1/health                   # phải KHÔNG trả lời (bị cắt) — gọi thẳng IP bị chặn
curl -m 5 -H "Host: agvs-api.hisoft.vn" http://<IP VPS>/api/v1/health   # giả tên miền khi gọi thẳng IP: cũng bị cắt
```

Mở `https://agvs-portal.hisoft.vn` (Portal) → đăng nhập Administrator → W-03 tạo
tài khoản cho nhóm.

Nếu tên miền hiện trang "Hệ thống đang bảo trì" của Hisoft dù container đang chạy: xem §11.

## 7. Cho cả nhóm dùng

| Client | Đặt gì |
| --- | --- |
| Web Portal | mở `https://agvs-portal.hisoft.vn` |
| Launcher | `AGVS_Laucher/.env.production`: `VITE_API_URL=https://agvs-api.hisoft.vn/api/v1`, rồi build lại bộ cài |
| Unity (Editor) | AGVS ▸ Mạng ▸ Chọn máy chủ Backend… ▸ VPS; Launcher bản dev phải trỏ cùng máy chủ |
| Bản build Simulator / Launcher | Admin tải lên ở W-15 (gói > 100 MB: §8); Launcher tự tải về từ `/api/v1/downloads/...` |

Thành viên nào làm task **đổi schema** (thêm migration) vẫn chạy Postgres local (`docker compose up -d postgres` ở gốc
repo). CSDL trên VPS chỉ nhận migration khi code đã merge và Duy triển khai lại.

## 8. Tải gói Simulator lớn hơn 100 MB (W-15)

Proxy Hisoft chặn mọi request tải lên lớn hơn 100 MB (trả 413), nên gói Simulator (~2 GB) không tải lên qua
`agvs-portal.hisoft.vn` được. **Tải về** qua Launcher không bị giới hạn này. Admin tải lên qua cửa quản trị:

```bash
# máy Admin — giữ cửa sổ này mở trong lúc tải lên
ssh -N -L 8080:127.0.0.1:8088 agvs@<IP VPS>
```

Mở trình duyệt `http://localhost:8080` (vẫn là Portal, đăng nhập như thường) → W-15 → tải gói lên. Xong thì Ctrl+C đóng
đường hầm. Cách này cần tài khoản SSH của VPS.

## 9. Cập nhật bản mới

VPS chạy nhánh **`main`** (bản demo, Duy 06/12). Merge vào `main` của Backend hoặc Web là VPS tự cập nhật trong khoảng 3 phút,
nhờ `auto-update.sh` chạy theo cron: hỏi GitHub, có commit mới thì sao lưu CSDL → `git reset` về `origin/main` → build lại API
(`docker compose up -d --build`) và / hoặc Web (`build-web.sh main`). Không cần mở cổng cho GitHub. Build lỗi thì bản cũ vẫn chạy
và lần sau thử lại (so với commit đã chạy thành công, lưu ở `backups/.deployed-api`, `backups/.deployed-web`).

Cài một lần:

```bash
cd /opt/agvs/AGVS-Backend && git fetch origin main && git checkout -B main origin/main   # VPS đang ở develop thì chuyển sang main
cd deploy && chmod +x auto-update.sh && ./auto-update.sh                                  # lần đầu: build cả API và Web theo main
crontab -e   # thêm dòng:
# */3 * * * * cd /opt/agvs/AGVS-Backend/deploy && ./auto-update.sh >> backups/auto-update.log 2>&1
```

Xem đã cập nhật chưa: `tail -f backups/auto-update.log`. Cập nhật tay ngay (không chờ cron): `./auto-update.sh`.

Cách tay cũ (khi cần chạy nhánh khác, vd. thử `develop`):

```bash
cd /opt/agvs/AGVS-Backend && git pull
cd deploy && ./backup.sh                                          # sao lưu trước khi migrate
docker compose -f docker-compose.prod.yml --env-file .env up -d --build
./build-web.sh develop
```

Lưu ý: đang bật cron mà chuyển tay sang nhánh khác thì lần chạy sau cron đưa về lại `main` — tắt dòng cron trước.

### Làm lại dữ liệu demo (xoá sạch CSDL)

Mất **toàn bộ** tài khoản, lớp, bài tự soạn, phiên tập, nhật ký và danh sách bản phát hành (file gói trong volume `releases-data`
vẫn còn nhưng phải tải lên lại ở W-15). Sao lưu trước:

```bash
cd /opt/agvs/AGVS-Backend && git pull && cd deploy
./backup.sh
docker compose -f docker-compose.prod.yml --env-file .env stop api
docker compose -f docker-compose.prod.yml --env-file .env exec postgres sh -c 'dropdb -U agvs --force agvs && createdb -U agvs agvs'
docker compose -f docker-compose.prod.yml --env-file .env up -d --build api   # migrate + seed (SEED_DEMO=true)
docker compose -f docker-compose.prod.yml --env-file .env logs api | grep -i seed  # "Seed demo: xong — … phiên tập"
```

## 10. Sao lưu và khôi phục

```bash
chmod +x backup.sh nginx/update-trusted-proxies.sh
crontab -e
# thêm các dòng:
30 2 * * * cd /opt/agvs/AGVS-Backend/deploy && ./backup.sh >> backups/backup.log 2>&1
0 4 * * 1  cd /opt/agvs/AGVS-Backend/deploy && ./nginx/update-trusted-proxies.sh >> backups/proxies.log 2>&1
```

Dòng thứ hai cập nhật danh sách proxy tin cậy mỗi thứ Hai (dải Cloudflare mới + các dải trong `nginx/agvs/trusted-proxies.extra`). Nên chép thư mục `backups/` về máy khác định kỳ (VPS hỏng là
mất cả bản sao lưu): `scp -r agvs@<IP VPS>:/opt/agvs/AGVS-Backend/deploy/backups ./`.

Khôi phục một bản:

```bash
docker compose -f docker-compose.prod.yml stop api
gunzip -c backups/agvs_YYYYMMDD_HHMMSS.sql.gz | docker compose -f docker-compose.prod.yml exec -T postgres \
  sh -c 'dropdb -U agvs agvs && createdb -U agvs agvs && psql -U agvs -d agvs'
docker compose -f docker-compose.prod.yml start api
```

Gói phát hành (W-15) nằm ở volume `agvs-prod_releases-data`, không có trong bản sao lưu CSDL; tải lại được từ bản build gốc.
File PDF giáo trình nằm ở volume `agvs-prod_manuals-data`; mất thì nạp lại PDF ở trang Giáo trình của Portal (Training Manager), mục lục trong CSDL vẫn còn nhưng file trả 404 tới khi nạp lại.
File model GLB của phương tiện tự thêm nằm ở volume `agvs-prod_vehicle-models-data`, cũng không có trong bản sao lưu CSDL. Giữ file nguồn (Blender / GLB) để tải lên lại; học viên đã tải model về máy vẫn mở được. Sao chép cả volume:

```bash
docker run --rm -v agvs-prod_vehicle-models-data:/data:ro -v "$PWD/backups":/out alpine tar czf /out/vehicle-models_$(date +%Y%m%d).tgz -C /data .
```

## 11. Gặp lỗi

| Hiện tượng | Xem |
| --- | --- |
| Tên miền hiện trang bảo trì của Hisoft, container vẫn chạy | `docker compose -f docker-compose.prod.yml logs nginx`. Không có dòng nào khi mở tên miền → Hisoft chưa chuyển request về cổng 80 (hỏi Hisoft). Có dòng `... via <IP> ...` nhưng request bị cắt → `<IP>` không nằm trong danh sách proxy tin cậy: thêm `<IP>/32` (hoặc dải IP Hisoft cung cấp) vào `nginx/agvs/trusted-proxies.extra` rồi chạy `./nginx/update-trusted-proxies.sh`. Proxy nội bộ Hisoft `192.168.50.1` đã có sẵn |
| Mọi người dùng cùng bị "Thử quá nhiều lần" | IP người dùng chưa đọc được: trong log nginx, IP đầu dòng phải là IP người dùng, không phải IP proxy. Kiểm tra như dòng trên |
| `api` khởi động lại liên tục | `docker compose -f docker-compose.prod.yml logs api` — thường là sai `POSTGRES_PASSWORD` hoặc `JWT_SIGNING_KEY` ngắn hơn 32 ký tự |
| nginx không lên | `docker compose -f docker-compose.prod.yml logs nginx` — thiếu biến tên miền trong `.env`, hoặc cổng 80 bị chương trình khác dùng |
| Portal đăng nhập xong vẫn bị đăng xuất | phải mở bằng `https://agvs-portal.hisoft.vn` (hoặc `http://localhost:8080` qua SSH tunnel) |
| Launcher báo lỗi mạng | `VITE_API_URL` của Launcher phải là `https://agvs-api.hisoft.vn/api/v1` |
| Tải gói lên báo 413 | gói > 100 MB: dùng §8 |

## 12. Xem log (Seq)

```bash
ssh -N -L 8081:127.0.0.1:8081 agvs@<IP VPS>
# mở http://localhost:8081, đăng nhập admin / SEQ_ADMIN_PASSWORD
```
