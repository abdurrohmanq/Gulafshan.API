#!/usr/bin/env bash
# Yangi Ubuntu 24.04 serverni bir martalik tayyorlash. root sifatida ishga tushiring:
#   sudo bash server-setup.sh deploy "ssh-ed25519 AAAA... sizning-kalitingiz"
# Nima qiladi: Docker o'rnatadi, "deploy" foydalanuvchisini yaratadi (SSH kalit bilan),
# root/parol bilan SSH kirishni o'chiradi, ufw (22, 80, 443), fail2ban, avtomatik xavfsizlik
# yangilanishlari, 2 GB swap va /opt/gulafshan papkasini tayyorlaydi.
set -euo pipefail

DEPLOY_USER="${1:?foydalanuvchi nomi kerak, masalan: deploy}"
SSH_PUBKEY="${2:?public SSH kalit kerak}"

# apt hech narsa so'ramasin (klaviatura, config fayllar va h.k.) — standart javoblar olinadi
export DEBIAN_FRONTEND=noninteractive
APT_OPTS=(-y -o Dpkg::Options::=--force-confdef -o Dpkg::Options::=--force-confold)

apt-get update
apt-get "${APT_OPTS[@]}" upgrade
apt-get "${APT_OPTS[@]}" install ca-certificates curl ufw fail2ban unattended-upgrades

# Docker (rasmiy repo)
if ! command -v docker >/dev/null; then
  install -m 0755 -d /etc/apt/keyrings
  curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
  chmod a+r /etc/apt/keyrings/docker.asc
  echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "$VERSION_CODENAME") stable" \
    > /etc/apt/sources.list.d/docker.list
  apt-get update
  apt-get "${APT_OPTS[@]}" install docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
fi

# Deploy foydalanuvchisi
id "$DEPLOY_USER" >/dev/null 2>&1 || adduser --disabled-password --gecos "" "$DEPLOY_USER"
usermod -aG docker "$DEPLOY_USER"
install -d -m 700 -o "$DEPLOY_USER" -g "$DEPLOY_USER" "/home/$DEPLOY_USER/.ssh"
grep -qxF "$SSH_PUBKEY" "/home/$DEPLOY_USER/.ssh/authorized_keys" 2>/dev/null \
  || echo "$SSH_PUBKEY" >> "/home/$DEPLOY_USER/.ssh/authorized_keys"
chown "$DEPLOY_USER:$DEPLOY_USER" "/home/$DEPLOY_USER/.ssh/authorized_keys"
chmod 600 "/home/$DEPLOY_USER/.ssh/authorized_keys"

# sudo huquqi: foydalanuvchiga parol o'rnatib, keyin qo'shing (ixtiyoriy):
#   passwd <user> && usermod -aG sudo <user>

# SSH: faqat kalit bilan, root kira olmaydi
# sshd birinchi topilgan qiymatni oladi: 50-cloud-init.conf (PasswordAuthentication yes)
# dan oldin o'qilishi uchun fayl nomi 00- bilan boshlanadi.
rm -f /etc/ssh/sshd_config.d/99-gulafshan.conf
cat > /etc/ssh/sshd_config.d/00-gulafshan.conf <<'CONF'
PasswordAuthentication no
KbdInteractiveAuthentication no
PermitRootLogin no
CONF
mkdir -p /run/sshd   # ssh.socket rejimida bu papka faqat ulanish paytida yaratiladi
sshd -t
# Ubuntu 24.04: ssh.socket ishlatiladi, har yangi ulanish config'ni qayta o'qiydi, reload shart emas.
# Eski usuldagi serverlarda ssh.service faol bo'lsa reload qilamiz.
if systemctl is-active --quiet ssh; then systemctl reload ssh; fi

# Firewall
ufw default deny incoming
ufw default allow outgoing
ufw allow OpenSSH
ufw allow 80/tcp
ufw allow 443/tcp
ufw --force enable

systemctl enable --now fail2ban
dpkg-reconfigure -f noninteractive unattended-upgrades

# Swap (Elasticsearch + build vaqtidagi xotira sakrashlari uchun)
if ! swapon --show | grep -q /swapfile; then
  fallocate -l 2G /swapfile && chmod 600 /swapfile && mkswap /swapfile && swapon /swapfile
  echo '/swapfile none swap sw 0 0' >> /etc/fstab
fi
# Elasticsearch talabi
echo 'vm.max_map_count=262144' > /etc/sysctl.d/99-elasticsearch.conf
sysctl --system >/dev/null

install -d -o "$DEPLOY_USER" -g "$DEPLOY_USER" /opt/gulafshan /opt/gulafshan/backups

echo "Tayyor. Endi yangi terminalda tekshiring: ssh $DEPLOY_USER@<server-ip>"
echo "MUHIM: root sessiyani yopishdan oldin deploy foydalanuvchisi bilan kira olishingizni tekshiring."
