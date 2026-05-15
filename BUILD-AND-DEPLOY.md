# Build and Deploy — Unifier GIS Module

## Prerequisites on your DEV machine
- .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0

## Prerequisites on gisstg SERVER (one time)
- .NET 8 Hosting Bundle: https://dotnet.microsoft.com/download/dotnet/8.0
- Run `iisreset` after installing

---

## Step 1 — Edit appsettings.json (BEFORE building)

Open `src\appsettings.json` and set:
```
"IntegrationPassword": "YOUR_ACTUAL_PASSWORD"
```

---

## Step 2 — Build and Publish (on dev machine)

Open Command Prompt in the folder containing this file and run:

```
cd src
dotnet publish -c Release -o ..\deploy
```

This creates a `deploy\` folder with everything needed.

---

## Step 3 — Copy to gisstg server

Copy the entire `deploy\` folder to:
```
C:\inetpub\wwwroot\unifier-module\deploy\
```

---

## Step 4 — Set up IIS (on gisstg, PowerShell as Administrator)

Run each command one at a time:

```powershell
# Create folder and logs
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\unifier-module\deploy\logs" -Force

# Import IIS module
Import-Module WebAdministration

# Create App Pool
New-WebAppPool -Name "unifier-gis-pool" -ErrorAction SilentlyContinue
Set-ItemProperty "IIS:\AppPools\unifier-gis-pool" managedRuntimeVersion ""
Set-ItemProperty "IIS:\AppPools\unifier-gis-pool" managedPipelineMode "Integrated"
Set-ItemProperty "IIS:\AppPools\unifier-gis-pool" startMode "AlwaysRunning"

# Create Application under Default Web Site
New-WebApplication -Name "fmp_unifier" -Site "Default Web Site" -PhysicalPath "C:\inetpub\wwwroot\unifier-module\deploy" -ApplicationPool "unifier-gis-pool" -ErrorAction SilentlyContinue

# Set permissions
$acl = Get-Acl "C:\inetpub\wwwroot\unifier-module\deploy"
$rule = New-Object System.Security.AccessControl.FileSystemAccessRule("IIS_IUSRS","Modify","ContainerInherit,ObjectInherit","None","Allow")
$acl.SetAccessRule($rule)
Set-Acl "C:\inetpub\wwwroot\unifier-module\deploy" $acl

# Restart pool
Restart-WebAppPool -Name "unifier-gis-pool"
```

---

## Step 5 — Test

Open browser:
```
https://gisstg.ashghal.gov.qa/fmp_unifier
```

Login with:
- contractor1 / Contractor@2024
- consultant1 / Consultant@2024
- reviewer1   / Reviewer@2024

---

## Updating after changes

1. Edit files in `src\`
2. Run `dotnet publish -c Release -o ..\deploy` again
3. Copy `deploy\` to server
4. Run `Restart-WebAppPool -Name "unifier-gis-pool"`
