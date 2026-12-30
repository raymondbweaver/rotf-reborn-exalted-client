# Builds this checkout's client\Build\RotfExalted.exe with Unity in batch mode. One Unity build at a time on this PC (they are heavy).
param([switch]$Dev)
$root = Split-Path $PSScriptRoot; $log = Join-Path $root '_local\unity-build.log'
New-Item -ItemType Directory -Force (Join-Path $root '_local') | Out-Null
# the figures that come with the game (147 MB, not in git): made anew when the models are younger than they are
$stock = "$root\client\Assets\StreamingAssets\World3D\figures.stock"; $young = Get-ChildItem "$root\client\Assets\Scripts\World3D\*.cs", "$root\client\Assets\StreamingAssets\Data\*" -File | Sort-Object LastWriteTime | Select-Object -Last 1
if (-not (Test-Path $stock) -or (Get-Item $stock).LastWriteTime -lt $young.LastWriteTime) { & powershell -NoProfile -ExecutionPolicy Bypass -File "$PSScriptRoot\side\stock.ps1" | Select-Object -Last 1; if ($LASTEXITCODE -ne 0) { 'the stock of figures failed'; exit 1 } }
$mutex = New-Object System.Threading.Mutex($false, 'Global\RotfRebornUnityBuild')
try { [void]$mutex.WaitOne() } catch [System.Threading.AbandonedMutexException] { }
try {
    $unity = 'C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe'
    $a = @('-batchmode', '-quit', '-projectPath', "`"$root\client`"", '-executeMethod', 'BuildScript.Windows', '-logFile', "`"$log`"")
    if ($Dev) { $a += '-dev' }
    $p = Start-Process $unity -ArgumentList $a -PassThru; $null = $p.Handle; $p.WaitForExit() # not -Wait: that also waits for Unity's idle compiler server and blocks the queue
    Select-String -Path $log -Pattern 'error CS\d+|^BUILD ' | Select-Object -ExpandProperty Line -Unique | Select-Object -First 30
    "exit $($p.ExitCode)"
    # the client needs the AIR client's unpacked SWF beside it for the login handshake; it is never committed
    $swf = @("$root\_local\client.swf", 'C:\temp\rotf-reborn-port\_local\client.swf') | Where-Object { Test-Path $_ } | Select-Object -First 1
    if ($p.ExitCode -eq 0 -and $swf) { Copy-Item $swf "$root\client\Build\client.swf" }
    exit $p.ExitCode
} finally { $mutex.ReleaseMutex() }
