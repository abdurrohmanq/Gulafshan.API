#!/usr/bin/env bash
# Kunlik backup: ikkala PostgreSQL bazasi, MinIO media va Identity RSA kaliti.
# cron (root yoki deploy foydalanuvchisi):
#   30 3 * * * /opt/gulafshan/scripts/backup.sh >> /var/log/gulafshan-backup.log 2>&1
# Backuplarni serverdan TASHQARIGA ham ko'chiring (rclone, scp yoki eskiz backup xizmati).
set -euo pipefail
cd "$(dirname "$0")/.."

set -a; source .env; set +a
BACKUP_DIR="${BACKUP_DIR:-/opt/gulafshan/backups}"
KEEP_DAYS="${KEEP_DAYS:-14}"
STAMP="$(date +%Y%m%d-%H%M%S)"
DEST="${BACKUP_DIR}/${STAMP}"
COMPOSE="docker compose -f docker-compose.prod.yml"

mkdir -p "$DEST"
echo "[$(date)] backup -> $DEST"

for db in GulafshanDb GulafshanIdentityDb; do
  $COMPOSE exec -T postgres pg_dump -U "$POSTGRES_USER" -d "$db" -Fc > "$DEST/$db.dump"
done

# MinIO va RSA kalit volume'lari (konteyner to'xtatilmaydi)
docker run --rm -v gulafshan_minio_data:/data:ro -v "$DEST:/backup" alpine \
  tar czf /backup/minio_data.tar.gz -C /data .
docker run --rm -v gulafshan_identity_keys:/keys:ro -v "$DEST:/backup" alpine \
  tar czf /backup/identity_keys.tar.gz -C /keys .

chmod -R go-rwx "$DEST"
find "$BACKUP_DIR" -mindepth 1 -maxdepth 1 -type d -mtime +"$KEEP_DAYS" -exec rm -rf {} +
echo "[$(date)] tayyor: $(du -sh "$DEST" | cut -f1)"

# Tiklash (namuna):
#   docker compose -f docker-compose.prod.yml exec -T postgres \
#     pg_restore -U "$POSTGRES_USER" -d GulafshanDb --clean --if-exists < backups/<sana>/GulafshanDb.dump
