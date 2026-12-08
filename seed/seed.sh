#!/usr/bin/env bash
# Carga los datos de demo en la base del CRM (contenedor `db` de docker compose).
# Requisito: `docker compose up -d` y que la API haya arrancado al menos una vez (migraciones).
set -euo pipefail
cd "$(dirname "$0")/.."
docker compose exec -T db psql -v ON_ERROR_STOP=1 -U crm -d crm < seed/seed.sql
