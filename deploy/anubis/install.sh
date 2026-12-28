#!/usr/bin/env bash
set -euo pipefail

REPOSITORY="${HUB_REPOSITORY:-altair-sossai/l4d2-playstats-hub}"
VERSION="${HUB_VERSION:-main}"

ANUBIS_VERSION="1.29.1"
ANUBIS_SHA256="daf114cf6c37402a7910e24144f77ab2d35b64dd1277dfeec7df4638a39890b5"
ANUBIS_URL="https://github.com/TecharoHQ/anubis/releases/download/v${ANUBIS_VERSION}/anubis_${ANUBIS_VERSION}_amd64.deb"

INSTANCE="l4d2"
SERVICE="anubis@${INSTANCE}"
CONFIG_DIR="/etc/anubis"
KEY_FILE="${CONFIG_DIR}/${INSTANCE}.key.env"
OVERRIDE_FILE="/etc/systemd/system/${SERVICE}.service.d/override.conf"
HEALTH_URL="http://127.0.0.1:9190/healthz"
BACKUP_DIR="/var/backups/l4d2-playstats-hub-anubis/$(date +%Y%m%d-%H%M%S)"
SOURCE_URL="https://raw.githubusercontent.com/${REPOSITORY}/${VERSION}/deploy/anubis"
FILES=(
  "${INSTANCE}.yaml"
  "${INSTANCE}.env"
  "override.conf"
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

target_of() {
  if [ "$1" = "override.conf" ]; then
    echo "${OVERRIDE_FILE}"
  else
    echo "${CONFIG_DIR}/$1"
  fi
}

require_machine() {
  if [ "$(id -u)" -ne 0 ]; then
    fail "Run this script as root."
  fi

  if ! command -v dpkg >/dev/null 2>&1 || [ "$(dpkg --print-architecture)" != "amd64" ]; then
    fail "This script needs Debian or Ubuntu on x86_64."
  fi
}

download_files() {
  step "Downloading the Anubis configuration of ${VERSION}"

  WORK_DIR="$(mktemp -d)"
  trap cleanup EXIT

  local file
  for file in "${FILES[@]}"; do
    curl -fsSL "${SOURCE_URL}/${file}" -o "${WORK_DIR}/${file}" || fail "Could not download ${file}. Anubis was not changed."
  done
}

install_package() {
  local installed
  installed="$(dpkg-query -W -f='${Version}' anubis 2>/dev/null || true)"

  if [ "${installed}" = "${ANUBIS_VERSION}" ]; then
    return
  fi

  step "Installing Anubis ${ANUBIS_VERSION}"
  curl -fsSL "${ANUBIS_URL}" -o "${WORK_DIR}/anubis.deb" || fail "Could not download Anubis. Nothing was changed."
  echo "${ANUBIS_SHA256}  ${WORK_DIR}/anubis.deb" | sha256sum --check --quiet || fail "The Anubis package is not the expected one. Nothing was changed."
  dpkg --install "${WORK_DIR}/anubis.deb" >/dev/null
  RESTART=1
}

create_key() {
  if [ -s "${KEY_FILE}" ]; then
    return
  fi

  step "Creating the key that signs the cookies in ${KEY_FILE}"
  (umask 077; printf 'ED25519_PRIVATE_KEY_HEX=%s\n' "$(od -An -N32 -tx1 /dev/urandom | tr -d ' \n')" >"${KEY_FILE}")
  RESTART=1
}

apply_files() {
  local file target
  for file in "${FILES[@]}"; do
    target="$(target_of "${file}")"

    if cmp -s "${WORK_DIR}/${file}" "${target}"; then
      continue
    fi

    if [ -f "${target}" ]; then
      mkdir -p "${BACKUP_DIR}"
      cp -p "${target}" "${BACKUP_DIR}/${file}"
    fi

    mkdir -p "$(dirname "${target}")"
    install -m 644 "${WORK_DIR}/${file}" "${target}"
    CHANGED+=("${file}")
    RESTART=1
  done
}

restore_files() {
  local file
  for file in "${CHANGED[@]}"; do
    if [ -f "${BACKUP_DIR}/${file}" ]; then
      cp -p "${BACKUP_DIR}/${file}" "$(target_of "${file}")"
    fi
  done
}

start_service() {
  systemctl daemon-reload
  systemctl enable --quiet "${SERVICE}"
  systemctl restart "${SERVICE}"

  for _ in $(seq 1 20); do
    if curl -fsS "${HEALTH_URL}" >/dev/null 2>&1; then
      return 0
    fi
    sleep 1
  done

  return 1
}

CHANGED=()
RESTART=0

require_machine
download_files
install_package
create_key
apply_files

if [ "${RESTART}" -eq 0 ] && systemctl is-active --quiet "${SERVICE}"; then
  step "Anubis is already up to date"
  exit 0
fi

step "Starting ${SERVICE}"

if ! start_service; then
  journalctl -u "${SERVICE}" -n 20 --no-pager || true
  restore_files
  start_service || true
  fail "Anubis did not start with the new configuration. The previous files were put back. nginx sends the comparisons straight to the site while it is stopped."
fi

step "Anubis ${ANUBIS_VERSION} is running"
