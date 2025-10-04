#!/bin/sh
cd "$(dirname "$0")"
dotnet run --configuration Release --project linq-grep.csproj -- "$@"
status=$?
echo "Exit code: $status"
exit $status
