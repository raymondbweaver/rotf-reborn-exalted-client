# unity.ps1 [-NewFigures]: builds this checkout with Unity (one build at a time on the whole PC, it waits its turn; 2 to 5 minutes) and puts the result where play.ps1 and theatre.ps1 take their game from (_local\game).
# Needed after changing a shader, a picture or another asset; scripts alone need only play.ps1. The figures that come with the game are left as they are unless -NewFigures: look at changed models with -nostock.
param([switch]$NewFigures)
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path; (Get-Process -Id $PID).PriorityClass = 'BelowNormal'
$stock = "$root\client\Assets\StreamingAssets\World3D\figures.stock"; if (-not $NewFigures -and (Test-Path $stock)) { (Get-Item $stock).LastWriteTime = Get-Date }
& powershell -NoProfile -ExecutionPolicy Bypass -File "$root\tools\build-client.ps1"; if ($LASTEXITCODE -ne 0) { "the build failed: _local\unity-build.log"; exit 1 }
$bad = Select-String "$root\_local\unity-build.log" -Pattern 'Shader error|Shader warning' | Select-Object -ExpandProperty Line -Unique | Select-Object -First 12; $bad
New-Item -ItemType Directory -Force "$root\_local\game" | Out-Null; robocopy "$root\client\Build" "$root\_local\game" /MIR /NFL /NDL /NJH /NJS /NP /XD '*DoNotShip*' '*BackUpThis*' | Out-Null; 'ready: _local\game'; exit 0
