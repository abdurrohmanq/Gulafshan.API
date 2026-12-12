#!/usr/bin/env bash
# GitHub Actions ishlamaganda: image'larni serverning o'zida build qilish va ishga tushirish.
# Repolar public bo'lgani uchun token kerak emas.
#
#   ./scripts/build-on-server.sh                 # hammasi: api, identity, web
#   ./scripts/build-on-server.sh api web         # faqat tanlanganlari
#
# Har safar: GitHub'dan oxirgi kodni oladi (/opt/gulafshan/src), image'ni compose kutgan
# nom bilan build qiladi (ghcr.io/abdurrohmanq/...:latest), deploy/ fayllarini yangilaydi
# (.env tegilmaydi) va servislarni qayta ishga tushiradi.
set -euo pipefail

main() {
  cd "$(dirname "$0")/.."
  local ROOT="$PWD"
  local SRC="$ROOT/src"
  local OWNER="abdurrohmanq"
  mkdir -p "$SRC"

  # nom | repo | branch | build context | Dockerfile | image | compose servis
  local ALL=(
    "api|Gulafshan.API|master|src|src/Gulafshan.API/Dockerfile|gulafshan-api|api"
    "identity|Gulafshan.Identity.API|master|.|Gulafshan.Identity.API/Dockerfile|gulafshan-identity-api|identity-api"
    "web|gulafshan-web|main|.|Dockerfile|gulafshan-web|web"
  )

  local selected=("$@")
  [ ${#selected[@]} -eq 0 ] && selected=(api identity web)

  local services=()
  for entry in "${ALL[@]}"; do
    IFS='|' read -r name repo branch ctx dockerfile image service <<<"$entry"
    [[ " ${selected[*]} " == *" $name "* ]] || continue

    echo "==> $repo ($branch)"
    if [ -d "$SRC/$repo/.git" ]; then
      git -C "$SRC/$repo" fetch --depth 1 origin "$branch"
      git -C "$SRC/$repo" reset --hard FETCH_HEAD
    else
      git clone --depth 1 --branch "$branch" "https://github.com/$OWNER/$repo.git" "$SRC/$repo"
    fi
    local sha
    sha="$(git -C "$SRC/$repo" rev-parse --short HEAD)"

    echo "==> build ghcr.io/$OWNER/$image ($sha)"
    docker build \
      -t "ghcr.io/$OWNER/$image:latest" \
      -t "ghcr.io/$OWNER/$image:$sha" \
      -f "$SRC/$repo/$dockerfile" "$SRC/$repo/$ctx"
    services+=("$service")
  done

  # deploy/ fayllarini Gulafshan.API repodan yangilash (.env va certbot/ tegilmaydi)
  if [ -d "$SRC/Gulafshan.API/deploy" ]; then
    cp "$SRC/Gulafshan.API/deploy/docker-compose.prod.yml" "$SRC/Gulafshan.API/deploy/.env.example" "$ROOT/"
    cp -r "$SRC/Gulafshan.API/deploy/nginx" "$SRC/Gulafshan.API/deploy/scripts" "$ROOT/"
    chmod +x "$ROOT"/scripts/*.sh
  fi

  if [ ${#services[@]} -eq 3 ]; then
    echo "==> butun stack'ni ishga tushirish"
    docker compose up -d
  else
    echo "==> ishga tushirish: ${services[*]}"
    docker compose up -d "${services[@]}"
  fi
  # nginx shablonlari o'zgargan bo'lsa nginx qayta yaratiladi
  local H
  H="$(cat nginx/templates/* | sha256sum)"
  if [ "$H" != "$(cat .nginx.hash 2>/dev/null)" ] && docker compose ps --status running nginx | grep -q nginx; then
    docker compose up -d --force-recreate nginx
  fi
  echo "$H" > .nginx.hash
  docker image prune -f >/dev/null
  docker compose ps
}

# Butun skript avval o'qib olinadi: yuqoridagi cp shu faylni ustidan yozsa ham ishlash buzilmaydi.
main "$@"
exit
