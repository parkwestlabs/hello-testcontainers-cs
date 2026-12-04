#!/bin/bash
# Mirrors .github/workflows/ci.yml so a local pass means CI passes.
# Keep the commands here in sync with the CI workflow.
set -euo pipefail

# Warnings are errors unless CI is explicitly set to something else (CI=false ./check.sh).
export CI="${CI:-true}"

# "::group::" / "::endgroup::" fold each section in GitHub Actions logs (plain text locally)

echo "::group::restore"
dotnet tool restore
dotnet restore --locked-mode
echo "::endgroup::"

echo "::group::vulnerable packages"
dotnet list package --vulnerable --include-transitive
echo "::endgroup::"

echo "::group::format check"
dotnet format --no-restore --verify-no-changes --severity info
echo "::endgroup::"

echo "::group::build"
dotnet clean
dotnet build -c Release --no-restore
echo "::endgroup::"

# needs Docker for Testcontainers
echo "::group::test with coverage"
dotnet test -c Release --no-build --coverage --coverage-output-format cobertura
echo "::endgroup::"

echo "::group::coverage gate"
dotnet reportgenerator \
  -reports:"artifacts/test/**/*.cobertura.xml" \
  -targetdir:"artifacts/coverage-report" \
  -reporttypes:"TextSummary;MarkdownSummaryGithub;Html" \
  minimumCoverageThresholds:lineCoverage=80 \
  minimumCoverageThresholds:branchCoverage=80
cat artifacts/coverage-report/Summary.txt
echo "::endgroup::"
