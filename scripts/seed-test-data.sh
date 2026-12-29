#!/bin/sh
# Adds test users and events, by running seed-test-data.sql in the database of compose.yaml.
# The application has to be running, with at least one account. For development only:
#   sh scripts/seed-test-data.sh

set -eu

scripts=$(dirname "$0")

docker compose -f "$scripts/../compose.yaml" exec -T database \
    psql -U postgres -d disposito < "$scripts/seed-test-data.sql"
