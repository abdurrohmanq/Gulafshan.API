# Gulafshan: production deploy

Bitta VPS (Ubuntu 24.04, 4 vCPU / 8 GB) ustida Docker Compose bilan butun tizim:

```
Internet -> nginx (80/443, Let's Encrypt)
  gulafshan.uz           -> web (Angular, gulafshan-web repo)
  www.gulafshan.uz       -> 301 gulafshan.uz
  api.gulafshan.uz       -> api:8080 (+ /hubs/ SignalR WebSocket)
  identity.gulafshan.uz  -> identity-api:8080
  media.gulafshan.uz     -> minio:9000 (faqat GET/HEAD)
Ichki tarmoq: postgres, elasticsearch, minio (tashqariga port yo'q)
```

Image'lar GitHub Actions'da build qilinadi va `ghcr.io/abdurrohmanq/...` ga push qilinadi.
Server faqat tayyor image'ni tortadi (serverda build yo'q).

| Fayl | Vazifasi |
|---|---|
| `docker-compose.prod.yml` | Barcha servislar |
| `.env.example` | Maxfiy qiymatlar namunasi (serverda `.env`) |
| `nginx/templates/` | Domenlar, SSL, SignalR, media proxy |
| `scripts/server-setup.sh` | Yangi serverni bir martalik sozlash |
| `scripts/init-ssl.sh` | Birinchi SSL sertifikat |
| `scripts/backup.sh` | Kunlik backup (Postgres, MinIO, RSA kalit) |

---

## 1. DNS

Domen panelida A yozuvlari, hammasi server IP'siga:

```
gulafshan.uz, www, api, identity, media  ->  <server-ip>
```

Tekshirish: `nslookup api.gulafshan.uz`

## 2. Serverni tayyorlash (bir marta)

O'z kompyuteringizda SSH kalit (yo'q bo'lsa): `ssh-keygen -t ed25519`

```bash
scp deploy/scripts/server-setup.sh root@<server-ip>:/root/
ssh root@<server-ip>
bash /root/server-setup.sh deploy "$(cat ~/.ssh/id_ed25519.pub)"   # kalitni o'zingiznikiga almashtiring
```

Skript Docker, `deploy` foydalanuvchisi, ufw (22/80/443), fail2ban, avtomatik
yangilanishlar va swap'ni sozlaydi, parol va root bilan SSH kirishni o'chiradi.
**Root sessiyani yopishdan oldin** yangi oynada `ssh deploy@<server-ip>` ishlashini tekshiring.

## 3. Fayllar va `.env`

```bash
ssh deploy@<server-ip>
cd /opt/gulafshan
# deploy/ papkasining ichidagilarni shu yerga ko'chiring (birinchi marta qo'lda, keyin CI o'zi yangilaydi):
#   o'z kompyuteringizdan: scp -r deploy/* deploy/.env.example deploy@<server-ip>:/opt/gulafshan/
cp .env.example .env && chmod 600 .env
nano .env
```

Parol yaratish: `openssl rand -base64 32 | tr -d '/+=' | cut -c1-32`

**Yangi qiymatlar bo'lishi shart** (repodagi `appsettings.json` dagi eski kalitlar ishlatilmasin):
- `TELEGRAM_BOT_TOKEN`: prod uchun **alohida bot** (BotFather). Bot polling bilan ishlaydi,
  bitta tokenni lokal dev va prod birga ishlatsa login buziladi.
- `PAYME_*`: Payme kabinetidan prod kalitlar. Kabinetda endpoint:
  `https://api.gulafshan.uz/api/v1/payme/merchant`
- `YANDEX_GEOCODER_API_KEY`: yangi kalit.
- Admin parollari, Postgres, Elasticsearch, MinIO parollari: yangi, kuchli.

## 4. GHCR'dan image tortish uchun login

GitHub -> Settings -> Developer settings -> Personal access tokens (classic) ->
faqat `read:packages` huquqi bilan token. Serverda:

```bash
echo "<token>" | docker login ghcr.io -u abdurrohmanq --password-stdin
```

## 5. GitHub Actions sozlamalari

Uchala repoda (Gulafshan.API, Gulafshan.Identity.API, gulafshan-web):
Settings -> Secrets and variables -> Actions

- Secrets: `DEPLOY_HOST` = server IP, `DEPLOY_USER` = `deploy`,
  `DEPLOY_SSH_KEY` = deploy uchun **alohida** private kalit
  (`ssh-keygen -t ed25519 -f gulafshan-deploy`, `.pub` qismini serverdagi
  `/home/deploy/.ssh/authorized_keys` ga qo'shing).
- Variables: `DEPLOY_ENABLED` = `true` (shu qo'yilmaguncha CI faqat image build qiladi).

Har bir repo'ning `master`/`main` branchiga push bo'lsa: image build -> ghcr.io -> serverda
`docker compose pull <servis> && docker compose up -d <servis>`.
Birinchi deploydan oldin har bir repoda workflow kamida bir marta ishlagan bo'lishi kerak
(Actions -> Build & Deploy -> Run workflow), aks holda image hali yo'q.

## 6. SSL va birinchi ishga tushirish

```bash
cd /opt/gulafshan
./scripts/init-ssl.sh          # DNS tayyor bo'lishi shart
docker compose pull
docker compose up -d
docker compose ps              # hammasi "healthy"/"running" bo'lsin
docker compose logs -f api identity-api
```

Sertifikatni `certbot` konteyneri o'zi yangilaydi, nginx har 6 soatda reload qiladi.

Tekshirish:
- `https://gulafshan.uz` ochiladi, `/orders` kabi sahifani yangilaganda ham ishlaydi
- `https://identity.gulafshan.uz/.well-known/openid-configuration` -> `issuer` https bilan
- Login, mahsulot rasmi yuklash (media.gulafshan.uz), bildirishnomalar (SignalR)
- Payme: avval `PAYME_CHECKOUT_BASE_URL=https://test.paycom.uz` va test kalit bilan sinang

## 7. Backup

```bash
crontab -e
30 3 * * * /opt/gulafshan/scripts/backup.sh >> /opt/gulafshan/backups/backup.log 2>&1
```

Backup `/opt/gulafshan/backups/<sana>/` ga yoziladi, 14 kundan eskilari o'chadi.
**Server o'zi buzilsa backup ham yo'qoladi**, shuning uchun nusxani tashqariga ham oling
(masalan o'z kompyuteringizga: `scp -r deploy@<ip>:/opt/gulafshan/backups ./`
yoki rclone bilan bulut storage'ga). Oyda bir marta tiklashni sinab ko'ring.

`identity_keys` (JWT RSA kalit) yo'qolsa barcha foydalanuvchilar qayta login qilishi kerak bo'ladi.

## Kundalik buyruqlar

```bash
cd /opt/gulafshan
docker compose ps
docker compose logs -f --tail=200 api
docker compose restart identity-api
docker stats                                   # RAM/CPU

# Rollback: .env da API_TAG=<eski commit sha>, keyin
docker compose up -d api

# MinIO konsoli (o'z kompyuteringizdan tunnel):
ssh -L 9001:127.0.0.1:9001 deploy@<server-ip>   # keyin http://localhost:9001
```

## Ma'lum cheklovlar

- Identity: Telegram login sessiyalari xotirada, shuning uchun faqat **bitta** `identity-api`
  nusxasi. Restart paytida kutilayotgan Telegram loginlar bekor bo'ladi.
- Identity: email yuborish hali stub (faqat log). Parolni tiklash va email tasdiqlash ishlamaydi.
- DataProtection kalitlari konteyner ichida: restartdan keyin eski reset-tokenlar yaroqsiz.
- Media storage: `pgsty/silo` (MinIO forki). Rasmiy MinIO image'lari endi yuklab bo'lmaydi.
  Yangi relizlarni vaqti-vaqti bilan tekshirib, `docker-compose.prod.yml` dagi tegni yangilang.
