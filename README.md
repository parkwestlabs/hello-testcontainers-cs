# Testcontainers C# .NET 10 Example

## Quick Start

```bash
dotnet restore

./check.sh

dotnet test

dotnet watch run --project src/MyApp
```

* test with coverage

```bash
dotnet test --coverage --coverage-output-format cobertura

dotnet reportgenerator \
  -reports:"artifacts/test/**/*.cobertura.xml" \
  -targetdir:"artifacts/coverage-report" \
  -reporttypes:"TextSummary;MarkdownSummaryGithub;JsonSummary;Html" \
  minimumCoverageThresholds:lineCoverage=80 \
  minimumCoverageThresholds:branchCoverage=80

cat artifacts/coverage-report/Summary.txt
open artifacts/coverage-report/index.html
```

## Init Project

```bash
dotnet --version
# 10.0.404

dotnet new update
# All template packages are up-to-date.

mkdir src tests

dotnet new blazor -o src/MyApp --interactivity Server

# test framework: MSTest
# test runner: MTP (Microsoft.Testing.Platform)
# coverage tool: Microsoft.CodeCoverage
dotnet new mstest -o tests/MyApp.Tests --sdk \
  --test-runner Microsoft.Testing.Platform \
  --coverage-tool Microsoft.CodeCoverage

dotnet add tests/MyApp.Tests reference src/MyApp

dotnet new sln -n MyApp
dotnet sln MyApp.slnx add src/MyApp
dotnet sln MyApp.slnx add tests/MyApp.Tests
```

```bash
# create UseArtifactsOutput true in Directory.Build.props
dotnet new buildprops --use-artifacts

# create Directory.Build.targets
dotnet new buildtargets

# enable CPM (Central Package Management) in Directory.Packages.props
dotnet new packagesprops

# to ensure dotnet version
dotnet new globaljson \
  --sdk-version 10.0.404 \
  --roll-forward latestPatch \
  --test-runner Microsoft.Testing.Platform

# create coverage settings
touch coverage.settings.xml

dotnet new tool-manifest
dotnet tool install dotnet-reportgenerator-globaltool
```

```bash
dotnet add src/MyApp package SonarAnalyzer.CSharp

dotnet add src/MyApp package Microsoft.EntityFrameworkCore.Design
dotnet add src/MyApp package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add tests/MyApp.Tests package Testcontainers.PostgreSql
```

### fix CRLF to LF

```bash
# unset core.autocrlf to use .gitattributes only
git config --show-origin --get-all core.autocrlf

git config --global --unset core.autocrlf
git config --local --unset core.autocrlf
```

```bash
# find and convert CRLF to LF based on .gitattributes
git ls-files --eol | grep crlf

# update index to lf
git add --renormalize .
git status
git commit -m "chore: convert crlf to lf"

# update working tree to lf
git rm --cached -r .
git reset --hard HEAD

# (optional) fix end_of_line based on .editorconfig
dotnet format whitespace
```

## Update Packages

```bash
# check all versions
dotnet package list --outdated
# or heck minor only
dotnet package list --outdated --highest-minor

# update all packages
dotnet package update
# or specific package
dotnet package update Microsoft.EntityFrameworkCore.Design@10.0.15

# (optional) re-generage packages.lock.json (in case error)
dotnet restore --force-evaluate
```

## Update .NET 10 to 11

```bash
dotnet --list-sdks
# 10.0.404 [/usr/local/share/dotnet/sdk]
# 11.0.100 [/usr/local/share/dotnet/sdk]
```

* update sdk version in `global.json`
* update `TargetFramework` in `Directory.Build.props`

```bash
dotnet restore
dotnet build
dotnet test
```
