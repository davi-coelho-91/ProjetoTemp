param([switch]$Install, [switch]$RunTests, [string]$DeviceSerial)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (!(Get-Command dotnet -ErrorAction SilentlyContinue)) {
    $sdk = Join-Path $env:LOCALAPPDATA 'Microsoft/dotnet'
    if (Test-Path "$sdk/dotnet.exe") { $env:PATH = "$sdk;$env:PATH"; $env:DOTNET_ROOT = $sdk }
}
if (!(Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Instale o .NET SDK 8.0.427. Consulte o README.' }
function Checked([scriptblock]$Action) { & $Action; if ($LASTEXITCODE -ne 0) { throw "Falha ao executar: $Action" } }
$androidSdk = $env:ANDROID_HOME
if (!$androidSdk) { $androidSdk = $env:ANDROID_SDK_ROOT }
if (!$androidSdk) { $androidSdk = Join-Path $env:LOCALAPPDATA 'Android/Sdk' }
if (!(Test-Path "$androidSdk/platforms/android-34")) { throw "Android SDK API 34 não encontrado em $androidSdk. Configure ANDROID_HOME conforme o README." }
$javaSdk = $env:JAVA_HOME
if (!$javaSdk -or !(Test-Path "$javaSdk/bin/java.exe")) { throw 'Configure JAVA_HOME para um JDK 17, conforme o README.' }
$adb = Join-Path $androidSdk 'platform-tools/adb.exe'
if (!(Test-Path $adb)) { throw 'Instale Android SDK Platform-Tools.' }
Write-Host 'Restaurando o BookShelf...' -ForegroundColor Green
Checked { dotnet workload restore src/BookShelf.App/BookShelf.App.csproj --skip-manifest-update }
if ($RunTests) { Checked { dotnet test tests/BookShelf.Tests -c Release } }
Checked { dotnet build src/BookShelf.App -c Debug "-p:AndroidSdkDirectory=$androidSdk" "-p:JavaSdkDirectory=$javaSdk" -p:EmbedAssembliesIntoApk=true }
$apk = Get-ChildItem src/BookShelf.App/bin/Debug -Recurse -Filter '*-Signed.apk' | Select-Object -First 1
if (!$apk) { throw 'O APK não foi gerado.' }
Write-Host "APK: $($apk.FullName)" -ForegroundColor Green
if ($Install) {
    $adbArgs = @()
    if ($DeviceSerial) { $adbArgs += @('-s', $DeviceSerial) }
    & $adb @adbArgs devices
    & $adb @adbArgs install -r $apk.FullName
    if ($LASTEXITCODE -ne 0) { throw 'Não foi possível instalar. Inicie um emulador ou conecte um Android com depuração USB autorizada.' }
    & $adb @adbArgs shell monkey -p br.edu.ifsp.bookshelf -c android.intent.category.LAUNCHER 1
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao abrir o aplicativo.' }
} else { Write-Host 'Para instalar e abrir em Android conectado/emulador: .\Start-BookShelf.ps1 -Install' }
