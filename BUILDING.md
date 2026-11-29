## Building from source

SimpleQR is a Windows Forms application targeting .NET 10 on Windows 10 version 2004 or later.

Install the .NET 10 SDK and, if using Visual Studio, the .NET desktop development workload. From the repository root, run:

```powershell
dotnet restore '.\SimpleQR.sln'
dotnet build '.\SimpleQR.sln' --configuration Release
```

To create a self-contained Windows x64 release that does not require users to install .NET separately:

```powershell
dotnet publish '.\SimpleQR\SimpleQR.vbproj' --configuration Release --runtime win-x64 --self-contained true --output '.\publish'
```

Zip all files in `publish` for distribution. Test QR generation and decoding, image saving, clipboard and screen capture, and update checks on Windows before release.
