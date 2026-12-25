$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "FacebookLite\FacebookLite.csproj"
Write-Host "=== Facebook Lite build ===" -ForegroundColor Cyan
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
  throw "Chua cai .NET 8 SDK. Cai tu https://dotnet.microsoft.com/download/dotnet/8.0"
}
dotnet restore $project
dotnet publish $project -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o (Join-Path $PSScriptRoot "publish")
Write-Host "Da tao ban build trong thu muc publish." -ForegroundColor Green
Write-Host "Can cai Microsoft Edge WebView2 Evergreen Runtime tren may dich."
