#!/usr/bin/env bash
# Birinchi marta Let's Encrypt sertifikatini olish (bir marta ishlatiladi).
# Shart: DNS A yozuvlari (DOMAIN, www, api, identity, media) server IP'siga qaragan bo'lishi kerak.
# Ishlatish: cd /opt/gulafshan && ./scripts/init-ssl.sh
set -euo pipefail
cd "$(dirname "$0")/.."

set -a; source .env; set +a
: "${DOMAIN:?.env da DOMAIN yo'q}"
: "${LETSENCRYPT_EMAIL:?.env da LETSENCRYPT_EMAIL yo'q}"

if [ -f "certbot/conf/live/${DOMAIN}/fullchain.pem" ]; then
  echo "Sertifikat allaqachon bor: certbot/conf/live/${DOMAIN}. Yangilashni certbot konteyneri o'zi qiladi."
  exit 0
fi

mkdir -p certbot/www certbot/conf

# Vaqtinchalik nginx: faqat 80-port, ACME tekshiruvi uchun
docker rm -f gulafshan-acme >/dev/null 2>&1 || true
docker run -d --name gulafshan-acme -p 80:80 \
  -v "$PWD/certbot/www:/usr/share/nginx/html:ro" nginx:1.27-alpine >/dev/null
trap 'docker rm -f gulafshan-acme >/dev/null 2>&1 || true' EXIT

docker run --rm \
  -v "$PWD/certbot/www:/var/www/certbot" \
  -v "$PWD/certbot/conf:/etc/letsencrypt" \
  certbot/certbot:latest certonly --webroot -w /var/www/certbot \
  --cert-name "${DOMAIN}" \
  -d "${DOMAIN}" -d "www.${DOMAIN}" -d "api.${DOMAIN}" -d "identity.${DOMAIN}" -d "media.${DOMAIN}" \
  --email "${LETSENCRYPT_EMAIL}" --agree-tos --no-eff-email --non-interactive

echo "Tayyor. Endi: docker compose -f docker-compose.prod.yml up -d"
