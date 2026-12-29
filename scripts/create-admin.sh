#!/bin/sh
# Makes an admin from an existing account, by running create-admin.sql in the database of compose.yaml.
# The application has to be running. Sign up on the website and confirm the email first, then:
#   sh scripts/create-admin.sh admin@example.com

set -eu

if [ $# -ne 1 ]; then
    echo "Usage: sh $0 <email address>" >&2
    exit 1
fi

scripts=$(dirname "$0")

docker compose -f "$scripts/../compose.yaml" exec -T database \
    psql -U postgres -d disposito -v "email=$1" < "$scripts/create-admin.sql"
