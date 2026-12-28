#!/usr/bin/env bash
set -euo pipefail

REPOSITORY="${HUB_REPOSITORY:-altair-sossai/l4d2-playstats-hub}"
VERSION="${HUB_VERSION:-main}"

SITES=(
  "l4d2.com.br"
  "unsafe.l4d2.com.br"
)
NGINX_DIR="/etc/nginx"
BACKUP_DIR="/var/backups/l4d2-playstats-hub-nginx/$(date +%Y%m%d-%H%M%S)"
SOURCE_URL="https://raw.githubusercontent.com/${REPOSITORY}/${VERSION}/deploy/nginx"
FILES=(
  "conf.d/websocket-upgrade.conf"
  "conf.d/rate-limit.conf"
  "conf.d/crawlers.conf"
  "conf.d/anubis.conf"
  "sites-available/${SITES[0]}"
  "sites-available/${SITES[1]}"
)

step() {
  printf '\n\033[1;34m==>\033[0m %s\n' "$1"
}

fail() {
  printf '\n\033[1;31mError:\033[0m %s\n' "$1" >&2
  exit 1
}

cleanup() {
  if [ -n "${WORK_DIR:-}" ] && [ -d "${WORK_DIR}" ]; then
    rm -rf "${WORK_DIR}"
  fi
}

require_nginx() {
  if [ "$(id -u)" -ne 0 ]; then
    fail "Run this script as root."
  fi

  if ! command -v nginx >/dev/null 2>&1; then
    fail "nginx is not installed on this machine."
  fi
}

download_files() {
  step "Downloading the nginx configuration of ${VERSION}"

  WORK_DIR="$(mktemp -d)"
  trap cleanup EXIT

  local file
  for file in "${FILES[@]}"; do
    mkdir -p "${WORK_DIR}/$(dirname "${file}")"
    curl -fsSL "${SOURCE_URL}/${file}" -o "${WORK_DIR}/${file}" || fail "Could not download ${file}. The nginx configuration was not changed."
  done
}

find_changes() {
  CHANGED=()

  local file
  for file in "${FILES[@]}"; do
    if ! cmp -s "${WORK_DIR}/${file}" "${NGINX_DIR}/${file}"; then
      CHANGED+=("${file}")
    fi
  done

  MISSING_LINKS=()

  local site
  for site in "${SITES[@]}"; do
    if [ ! -e "${NGINX_DIR}/sites-enabled/${site}" ]; then
      MISSING_LINKS+=("${site}")
    fi
  done
}

backup_files() {
  mkdir -p "${BACKUP_DIR}"

  local file
  for file in "${CHANGED[@]}"; do
    if [ -f "${NGINX_DIR}/${file}" ]; then
      mkdir -p "${BACKUP_DIR}/$(dirname "${file}")"
      cp -p "${NGINX_DIR}/${file}" "${BACKUP_DIR}/${file}"
    fi
  done
}

apply_files() {
  local file
  for file in "${CHANGED[@]}"; do
    install -m 644 "${WORK_DIR}/${file}" "${NGINX_DIR}/${file}" || return 1
  done

  local site
  for site in "${MISSING_LINKS[@]}"; do
    ln -sfn "${NGINX_DIR}/sites-available/${site}" "${NGINX_DIR}/sites-enabled/${site}" || return 1
  done

  nginx -t && systemctl reload nginx
}

restore_files() {
  local file
  for file in "${CHANGED[@]}"; do
    if [ -f "${BACKUP_DIR}/${file}" ]; then
      cp -p "${BACKUP_DIR}/${file}" "${NGINX_DIR}/${file}"
    else
      rm -f "${NGINX_DIR}/${file}"
    fi
  done

  local site
  for site in "${MISSING_LINKS[@]}"; do
    rm -f "${NGINX_DIR}/sites-enabled/${site}"
  done
}

require_nginx
download_files
find_changes

if [ "${#CHANGED[@]}" -eq 0 ] && [ "${#MISSING_LINKS[@]}" -eq 0 ]; then
  step "The nginx configuration is already up to date"
  exit 0
fi

step "Updating the nginx configuration: ${CHANGED[*]:-the links of the sites}"
backup_files

if ! apply_files; then
  restore_files
  fail "nginx refused the new configuration. The previous files were put back and the site keeps running with them."
fi

step "nginx updated. The replaced files are in ${BACKUP_DIR}"
