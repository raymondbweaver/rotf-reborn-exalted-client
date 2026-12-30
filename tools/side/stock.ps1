# stock.ps1 [-Megabytes 147] [-Hands 12] [-Out file]: makes the figures that come with the game (client/Assets/StreamingAssets/World3D/figures.stock, not in git) in about a minute and a half, without Unity.
# Run it before every Unity build: whenever FigureStore.Version or a model changes, an old file is not wrong, only useless (every figure is then made on the player's PC, as before).
param([int]$Megabytes = 147, [int]$Hands = 12, [string]$Out)
. "$PSScriptRoot\lib.ps1"; if (-not $Out) { $Out = "$Root\client\Assets\StreamingAssets\World3D\figures.stock" }; $exe = "$Root\_local\stocktool"; $slot = Enter-Slot 'Photo' $Photos
try {
  $b = dotnet build "$Root\tests\Figures.Tests\Figures.Tests.csproj" -c Release -v q -nologo -nodeReuse:false -o $exe 2>&1; $bad = $b | Select-String ' error ' | Select-Object -ExpandProperty Line -Unique | Select-Object -First 12; if ($bad) { $bad; exit 1 }
  & "$exe\Figures.Tests.exe" $Root stock $Out $Megabytes $Hands; exit $LASTEXITCODE
} finally { Exit-Slot $slot }
