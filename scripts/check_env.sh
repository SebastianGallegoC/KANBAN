#!/usr/bin/env bash
set -euo pipefail

echo "== Environment check for KANBAN project =="

check() {
  name="$1"
  shift
  cmd=("$@")
  if command -v "${cmd[0]}" >/dev/null 2>&1; then
    printf "%-20s: " "$name"
    "${cmd[@]}" 2>&1 | head -n 1
  else
    printf "%-20s: NOT FOUND\n" "$name"
  fi
}

check "dotnet" dotnet --version || true
if command -v dotnet >/dev/null 2>&1; then
  echo -n "dotnet sdks    : "; dotnet --list-sdks || true
fi

check "node" node --version || true
check "npm" npm --version || true

# Check global angular cli; suggest npx if missing
if command -v ng >/dev/null 2>&1; then
  printf "%-20s: " "angular-cli (ng)"
  ng version 2>&1 | head -n 1 || true
else
  echo "angular-cli (ng)    : NOT FOUND (you can use 'npx -p @angular/cli ng version' or install globally)"
fi

# Docker (client)
if command -v docker >/dev/null 2>&1; then
  printf "%-20s: " "docker"
  docker --version 2>&1 | head -n1 || true
  # Docker daemon
  if docker info >/dev/null 2>&1; then
    echo "docker daemon     : running"
  else
    echo "docker daemon     : NOT RUNNING or permission denied"
  fi
else
  printf "%-20s: NOT FOUND\n" "docker"
fi

check "docker-compose" docker compose version || check "docker-compose" docker-compose --version || true

check "git" git --version || true

echo
echo "Expected versions (recommended):"
echo " - dotnet: 8.x"
echo " - node: 18.x or 20.x"
echo " - npm: bundled with node (>=8.x)"
echo " - docker: Docker Desktop with Compose (WSL2 on Windows recommended)"

echo
echo "If something is 'NOT FOUND', install it (see README or ask me to add install scripts)."

exit 0
