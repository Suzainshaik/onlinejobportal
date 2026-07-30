#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR=$(pwd)
echo "Repository root: $ROOT_DIR"

mkdir -p dotnetapp
mkdir -p angularapp

echo "Moving backend projects to dotnetapp/..."
if [ -d src/RecruitmentPortal.API ]; then mv src/RecruitmentPortal.API dotnetapp/; fi
if [ -d src/RecruitmentPortal.Domain ]; then mv src/RecruitmentPortal.Domain dotnetapp/; fi
if [ -d src/RecruitmentPortal.Persistence ]; then mv src/RecruitmentPortal.Persistence dotnetapp/; fi

echo "Moving frontend to angularapp/..."
if [ -d src/frontend ]; then mv src/frontend angularapp/; fi

# Clean up empty src folder
if [ -d src ] && [ -z "$(ls -A src)" ]; then rmdir src; fi

echo "Updating solution file to reference moved projects (if dotnet is available)"
if command -v dotnet >/dev/null 2>&1; then
  # remove old paths if present
  set +e
  dotnet sln remove src/RecruitmentPortal.API/RecruitmentPortal.API.csproj >/dev/null 2>&1
  dotnet sln remove src/RecruitmentPortal.Persistence/RecruitmentPortal.Persistence.csproj >/dev/null 2>&1
  dotnet sln remove src/RecruitmentPortal.Domain/RecruitmentPortal.Domain.csproj >/dev/null 2>&1
  set -e

  dotnet sln add dotnetapp/RecruitmentPortal.Domain/RecruitmentPortal.Domain.csproj || true
  dotnet sln add dotnetapp/RecruitmentPortal.Persistence/RecruitmentPortal.Persistence.csproj || true
  dotnet sln add dotnetapp/RecruitmentPortal.API/RecruitmentPortal.API.csproj || true
fi

echo "Update complete. Please verify the new paths: dotnetapp/ and angularapp/."
echo "You may need to run 'dotnet restore' in dotnetapp/RecruitmentPortal.API and 'npm install' in angularapp/.'"
