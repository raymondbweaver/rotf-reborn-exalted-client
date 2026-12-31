# theatre.ps1 -Out folder [-Scenes gods,snow] [-First] [-Both] [-Cast "Name,Name"] [-Gear "Knight=Sword;Shield;Armour;Ring"] [-Boss Name] [-Also "-nostock"] [-NoBuild]: plays the living scenes of World3D/TheatreScenes.cs one after
# the other in the real game, offline and on a desktop nobody sees, and leaves of each: stills (t*.png), the clip's frames (clip\f*.jpg, 15 a second), strips of twelve frames (strip-*.jpg) and clip.webp. docs/THEATRE.md
param([Parameter(Mandatory)][string]$Out, [string[]]$Scenes = @('gods', 'snow', 'beach', 'crypt', 'throne', 'town', 'abilities', 'row', 'death', 'forms'), [switch]$First, [switch]$Both, [string]$Cast, [string]$Gear, [string]$Boss, [string]$Also, [switch]$NoBuild)
. "$PSScriptRoot\lib.ps1"; New-Item -ItemType Directory -Force $Out, "$Root\_local" | Out-Null; $Out = (Resolve-Path $Out).Path; $Scenes = @($Scenes | ForEach-Object { $_ -split ',' } | Where-Object { $_ })
$views = if ($Both) { @('above', 'first') } elseif ($First) { @('first') } else { @('above') }; $work = "$Root\_local\theatre-$PID"; New-Item -ItemType Directory -Force $work | Out-Null
$todo = @(foreach ($v in $views) { foreach ($s in $Scenes) {
  $more = ''; if ($v -eq 'first') { $more += ' -first' }; if ($Cast) { $more += " -cast `"$Cast`"" }; if ($Gear) { $more += " -gear `"$Gear`"" }; if ($Boss) { $more += " -boss `"$Boss`"" }; if ($Also) { $more += " $Also" }; if (Test-Path "$Out\$s-$v") { Remove-Item "$Out\$s-$v" -Recurse -Force -Confirm:$false }
  # the capture only answers what the menus ask at the start; the theatre never connects to it
  "$s-$v|55050|capture|-offline {web} -theatre $s {dir}$more -screen-width 1920 -screen-height 1080" | Set-Content "$work\$s-$v.txt" -Encoding ascii; "$s-$v" } })
if (-not $NoBuild) { '' | Set-Content "$work\none.txt" -Encoding ascii; $b = @(& "$PSScriptRoot\play.ps1" -Jobs "$work\none.txt" -Out $Out); if ($b -match ' error ') { $b; exit 1 } }
$one = { param($name, $jobs, $out, $tools)
  for ($try = 1; $try -le 4; $try++) { # scenes play in real time: when the PC is too busy the clip has holes, and the scene is played again
    if ($try -gt 1) { "   played again, the PC was too busy ($try)"; Remove-Item "$out\$name" -Recurse -Force -Confirm:$false }
    & "$tools\play.ps1" -Jobs $jobs -Out $out -Wait 200 -NoBuild; Select-String "$out\$name\log.txt" -Pattern '^theatre:|^clip:' -ErrorAction SilentlyContinue | ForEach-Object { '   ' + $_.Line }; python -I "$tools\theatre_strip.py" "$out\$name" $name; if ($LASTEXITCODE -ne 3) { break } } }
# two at a time; play.ps1 waits for the slots that all sessions on this PC share
$next = 0; $running = @(); while ($next -lt $todo.Count -or $running.Count) {
  while ($running.Count -lt 2 -and $next -lt $todo.Count) { $n = $todo[$next++]; $running += Start-Job -ScriptBlock $one -ArgumentList $n, "$work\$n.txt", $Out, $PSScriptRoot }
  Wait-Job $running -Any | Out-Null; foreach ($j in @($running | Where-Object State -ne 'Running')) { Receive-Job $j; Remove-Job $j; $running = @($running | Where-Object Id -ne $j.Id) } }
Remove-Item $work -Recurse -Force -Confirm:$false
