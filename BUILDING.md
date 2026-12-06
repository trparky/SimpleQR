## Building from Source

### Prerequisites
Install dependencies using winget:
```powershell
winget install -e --id Git.Git
winget install -e --id Microsoft.DotNet.SDK.10
```

### Clone the Repository
```powershell
git clone https://github.com/trparky/SimpleQR.git
cd .\SimpleQR\
```

### Restore Required Packages
```powershell
dotnet restore '.\SimpleQR.sln'
```

### Compile Time
```powershell
dotnet build '.\SimpleQR.sln' --configuration Release
dotnet publish '.\SimpleQR\SimpleQR.vbproj' --configuration Release --runtime win-x64 --self-contained true --output '.\publish'
```
