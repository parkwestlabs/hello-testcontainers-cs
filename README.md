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
  -reports:"TestResults/**/*.cobertura.xml" \
  -targetdir:"TestResults/CoverageReport" \
  -reporttypes:"TextSummary;MarkdownSummaryGithub;JsonSummary;Html" \
  minimumCoverageThresholds:lineCoverage=80 \
  minimumCoverageThresholds:branchCoverage=80

cat TestResults/CoverageReport/Summary.txt
open TestResults/CoverageReport/index.html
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
dotnet package list --outdated

dotnet package update

# re-generage packages.lock.json
dotnet restore --force-evaluate
```

```bash
dotnet add src/MyApp package SonarAnalyzer.CSharp

dotnet add src/MyApp package Microsoft.EntityFrameworkCore.Design
dotnet add src/MyApp package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add tests/MyApp.Tests package Testcontainers.PostgreSql
```

```bash
# fix CHARSET ENDOFLINE FINALNEWLINE
dotnet format whitespace

# find and convert CRLF to LF
git ls-files --eol | grep "i/crlf\|w/crlf"
git add --renormalize .
```
