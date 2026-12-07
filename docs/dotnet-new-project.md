# .NET new project setup

Steps for creating a new .NET project with the same layout as this repository.

## Tech stack

- **.NET 11 SDK**, pinned with `global.json`
- **Blazor Server** (interactive server rendering) for the UI
- **Entity Framework Core 11** with **PostgreSQL** (Npgsql) for data access
- **MSTest** on Microsoft.Testing.Platform, with **Microsoft.CodeCoverage** for coverage
- **bUnit** for Blazor component tests
- **Testcontainers** (PostgreSQL) for database tests
- **SonarAnalyzer.CSharp** for static analysis
- **ReportGenerator** for the coverage gate
- **Central Package Management** and artifacts output for build settings

## Create the projects

```bash
dotnet --version
# 11.0.100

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

## Shared build settings

```bash
# create UseArtifactsOutput true in Directory.Build.props
dotnet new buildprops --use-artifacts

# create Directory.Build.targets
dotnet new buildtargets

# enable CPM (Central Package Management) in Directory.Packages.props
dotnet new packagesprops

# to ensure dotnet version
dotnet new globaljson \
  --sdk-version 11.0.100 \
  --roll-forward latestPatch \
  --test-runner Microsoft.Testing.Platform

dotnet new tool-manifest
dotnet tool install dotnet-reportgenerator-globaltool

# .gitignore: start with only the artifacts output folder
printf 'artifacts/\n' > .gitignore
```

- **`global.json`** pins the SDK, so every machine and CI runner builds with the same version.
- **CPM** keeps each package version in one file, so projects cannot drift apart.
- **Artifacts output** puts build output in one `artifacts/` folder, which `.gitignore` excludes.
- **`.editorconfig`**: write only the settings the project needs. `dotnet new editorconfig` generates about 390 lines, which is more than most projects need. The BOM step below relies on the `charset` line.

```bash
cat > .editorconfig <<'EOF'
root = true

[*]
charset = utf-8
end_of_line = lf
insert_final_newline = true
trim_trailing_whitespace = true
EOF
```
- **`coverage.settings.xml`** must be valid XML, so do not leave it empty. Copy the format from this repository's file, then list the template files to exclude.

## Analyzers

```bash
dotnet add src/MyApp package SonarAnalyzer.CSharp
```

- This adds `<PackageReference>` to `MyApp.csproj`.
- Analyzers should apply to all projects, so move the whole block to `Directory.Build.props`.

## Packages

```bash
dotnet add src/MyApp package Microsoft.EntityFrameworkCore.Design
dotnet add src/MyApp package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add tests/MyApp.Tests package Testcontainers.PostgreSql
dotnet add tests/MyApp.Tests package bunit
```

## Lock file

Set `<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>` in `Directory.Build.props`, then run `dotnet restore`.

- The first restore creates `packages.lock.json` in each project. Commit it with the code, so it is included in the first commit.
- CI runs `dotnet restore --locked-mode`, which fails when the lock file does not match the package versions.
- To change versions, use `dotnet package update`. It updates the lock file together with `Directory.Packages.props`.

## Before the first commit: line endings and BOM

Do these before the first commit, so the first commit contains only the cleaned files.

### 1. Set `.gitattributes`

The repository then stores LF, whatever OS and Git settings each contributor uses. Without it, the line endings in the repository depend on each person's Git configuration, and CRLF files can be committed.

```bash
# store text files as LF in the repository
printf '* text=auto eol=lf\n' > .gitattributes

git add .
```

### 2. Remove the BOM

- **Why**: `.editorconfig` sets `charset = utf-8` (without BOM). `dotnet new` adds a BOM to some files. In a check on one machine, 14 of 23 generated text files had one, with both .NET 10.0.404 and 11.0.100.

```bash
# list staged files that start with a BOM (EF BB BF)
for f in $(git ls-files); do head -c3 "$f" | xxd -p | grep -q '^efbbbf' && echo "$f"; done

# remove the BOM from all staged files
perl -i -pe 's/\A\xEF\xBB\xBF//' $(git ls-files)

# stage the changed files again
git add .
```

### 3. Check

```bash
# every text file should show i/lf
git ls-files --eol

# no output means no BOM is left
for f in $(git ls-files); do head -c3 "$f" | xxd -p | grep -q '^efbbbf' && echo "$f"; done
```

`i/` is the repository, and `w/` is the working tree.

## Reference: line endings for existing projects

### Line endings depend on the SDK version

The files that `dotnet new` writes differ by SDK version. In a check on one machine, the same Blazor template was written with CRLF by .NET 10.0.404 and with LF by .NET 11.0.100. If you upgrade a project from .NET 10, the steps above keep the repository consistent.

### Existing project with CRLF in its history

Do this before any other commit, so the conversion is one separate commit. The BOM steps above also apply.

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
# WARNING: `git reset --hard` discards all uncommitted changes.
# Commit or stash your work first.
git rm --cached -r .
git reset --hard HEAD

# (optional) fix end_of_line based on .editorconfig
dotnet format whitespace
```
