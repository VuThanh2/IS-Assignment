#!/bin/bash
# Docker init script: tạo role app_user cho API. Mật khẩu đọc từ biến môi trường APP_DB_PASSWORD (.env),
# truyền vào psql dưới dạng biến nên không nằm trong file SQL nào.
set -e

psql -v ON_ERROR_STOP=1 \
     -v app_password="$APP_DB_PASSWORD" \
     --username "$POSTGRES_USER" \
     --dbname "$POSTGRES_DB" <<'EOSQL'
CREATE ROLE app_user WITH LOGIN PASSWORD :'app_password'
    NOSUPERUSER NOCREATEDB NOCREATEROLE NOREPLICATION NOBYPASSRLS;
EOSQL
