# GitHubInnoUpdaterTest

Small C# WinForms application for testing:

C# app -> GitHub Releases -> Inno Setup -> automatic update

## 1. Create a GitHub repository

Create a public repository, for example:

`GitHubInnoUpdaterTest`

Put this project in that repository.

## 2. Configure the app

Edit `MainForm.cs`:

```csharp
private const string GitHubOwner = "nkuthalomakonco";
private const string GitHubRepo = "GitHubInnoUpdaterTest";
```

Example:

```csharp
private const string GitHubOwner = "nkuthalomakonco";
private const string GitHubRepo = "GitHubInnoUpdaterTest";
```

## 3. Create version 1.0.0

Commit and push:

```bash
git add .
git commit -m "Initial updater test"
git push origin main
```

Then create the first release:

```bash
git tag v1.0.0
git push origin v1.0.0
```

GitHub Actions builds:

`GitHubInnoUpdaterTest-Setup.exe`

and attaches it to release `v1.0.0`.

## 4. Install v1.0.0

Download the installer from the GitHub release and install it.

The app installs into:

`%LOCALAPPDATA%\GitHubInnoUpdaterTest`

## 5. Test the update

Change something visible in `MainForm.cs`, for example:

```csharp
Text = "GitHub + Inno Setup Updater Test - VERSION 1.0.1";
```

Commit it and create:

```bash
git tag v1.0.1
git push origin v1.0.1
```

GitHub Actions builds a new installer and publishes release `v1.0.1`.

Open the already-installed v1.0.0 application and click:

`Check for Updates`

It should:

1. Call GitHub Releases API.
2. Detect v1.0.1.
3. Download `GitHubInnoUpdaterTest-Setup.exe`.
4. Start Inno Setup silently.
5. Close the old application.
6. Install v1.0.1.
7. Launch the updated application.

## Local Inno Setup test

You can also build locally.

Publish:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:Version=1.0.0 `
  -o publish
```

Set the version:

```powershell
$env:APP_VERSION="1.0.0"
```

Then run Inno Setup Compiler against:

`installer.iss`

The GitHub Actions workflow performs these same steps automatically.
