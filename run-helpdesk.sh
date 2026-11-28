#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$(realpath "$0")")"
read -rsp 'SQL Server password: ' HELPDESK_SQL_PASSWORD
echo
export HELPDESK_SQL_PASSWORD
exec dotnet run --project HelpDesk.csproj
