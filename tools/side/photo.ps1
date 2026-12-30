# photo.ps1 out.png items|dress|creatures "names" [more]: builds the preview tool from this checkout and takes pictures without the game (see tests/Icons.Tests/Photo.cs). Seconds, no window.
. "$PSScriptRoot\lib.ps1"; $slot = Enter-Slot 'Photo' $Photos
try {
  Push-Location $Root; $b = dotnet build tests/Icons.Tests -c Release -v q -nologo -nodeReuse:false 2>&1; $bad = $b | Select-String ' error ' | Select-Object -ExpandProperty Line -Unique | Select-Object -First 12
  if ($bad) { $bad | ForEach-Object { ($_ -replace [regex]::Escape($Root), '.') -replace '\[.*csproj\]', '' }; exit 1 }
  $a = @('.', 'photo') + $args; dotnet tests/Icons.Tests/bin/Release/net11.0/Icons.Tests.dll @a; exit $LASTEXITCODE
} finally { Pop-Location; Exit-Slot $slot }
