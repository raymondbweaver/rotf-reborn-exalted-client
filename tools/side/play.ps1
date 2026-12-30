# play.ps1 -Jobs file -Out folder [-Wait 45] [-NoBuild]: compiles the scripts of this checkout into its own copy of the game (no Unity, seconds) and runs each line of the file on a desktop nobody sees.
# A line: name|connection|capture|switches with {web} and {dir}, for example  gods|55050|capture|-offline {web} -figures gods {dir} -pose stand -zoom 2 -screen-width 1600 -screen-height 900
# Two clients at once on the whole PC: it waits for a slot. Changed shaders, pictures and other assets are not in it: those need Unity, tell the main session.
param([Parameter(Mandatory)][string]$Jobs, [Parameter(Mandatory)][string]$Out, [int]$Wait = 45, [switch]$NoBuild)
. "$PSScriptRoot\lib.ps1"; $game = "$Root\_local\game"; New-Item -ItemType Directory -Force "$Root\_local", $Out | Out-Null; $Out = (Resolve-Path $Out).Path
if (-not $NoBuild) {
  if (-not (Test-Path "$game\RotfExalted.exe")) { robocopy "$Main\magic\client\Build" $game /E /NFL /NDL /NJH /NJS /NP /XD '*DoNotShip*' '*BackUpThis*' | Out-Null }
  $slot = Enter-Slot 'Photo' $Photos; try { $b = dotnet build "$Root\tools\side\Game.csproj" -c Release -v q -nologo -nodeReuse:false 2>&1 } finally { Exit-Slot $slot }
  $bad = $b | Select-String ' error ' | Select-Object -ExpandProperty Line -Unique | Select-Object -First 12; if ($bad) { $bad | ForEach-Object { $_ -replace [regex]::Escape($Root), '.' }; exit 1 }
  Copy-Item "$Root\tools\side\bin\Release\netstandard2.1\Assembly-CSharp.dll" "$game\RotfExalted_Data\Managed\Assembly-CSharp.dll" -Force; robocopy "$Root\client\Assets\StreamingAssets" "$game\RotfExalted_Data\StreamingAssets" /E /XF *.meta /NFL /NDL /NJH /NJS /NP | Out-Null
  if (Test-Path "$Root\_local\store") { Remove-Item "$Root\_local\store" -Recurse -Force -Confirm:$false } # models of the last build
}
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class Desk {
 [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct SI { public int cb; public string r, desk, title; public int x,y,w,h,cx,cy,fill,flags; public short show, r2; public IntPtr r3,i,o,e; }
 [StructLayout(LayoutKind.Sequential)] struct PI { public IntPtr p,t; public int pid,tid; }
 [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr CreateDesktopW(string n, IntPtr a, IntPtr b, int f, uint acc, IntPtr s);
 [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern bool CreateProcessW(string app, System.Text.StringBuilder cmd, IntPtr a, IntPtr b, bool inh, int fl, IntPtr env, string dir, ref SI si, out PI pi);
 static IntPtr d;
 public static int Run(string cmd, string dir) { if (d==IntPtr.Zero) d = CreateDesktopW("rotftest", IntPtr.Zero, IntPtr.Zero, 0, 0x10000000, IntPtr.Zero); if (d==IntPtr.Zero) throw new Exception("desk "+Marshal.GetLastWin32Error());
  var si = new SI(); si.cb = Marshal.SizeOf(typeof(SI)); si.desk = "rotftest"; PI pi; if (!CreateProcessW(null, new System.Text.StringBuilder(cmd), IntPtr.Zero, IntPtr.Zero, false, 0, IntPtr.Zero, dir, ref si, out pi)) throw new Exception("proc "+Marshal.GetLastWin32Error()); return pi.pid; } }
'@
foreach ($line in Get-Content $Jobs) {
  if (-not $line.Trim()) { continue }; $j = $line.Split('|'); $dir = Join-Path $Out $j[0]; New-Item -ItemType Directory -Force $dir | Out-Null; $slot = Enter-Slot 'Client' $Clients
  try {
    $p = Get-Random -Minimum 20000 -Maximum 29000; $web = $p + 10000; $srv = Start-Process python -ArgumentList "-I C:\temp\rotf-reborn-port\tools\replay_server.py $($j[2]).frames $($j[1]) $p --http $web" -WorkingDirectory $Main -WindowStyle Hidden -PassThru
    $sw = $j[3].Replace('{web}', "$web").Replace('{dir}', "`"$dir`""); $id = [Desk]::Run("`"$game\RotfExalted.exe`" $sw -port $p -store `"$Root\_local\store`" -optionsfile `"$dir\options.json`" -logFile `"$dir\log.txt`" -screen-fullscreen 0", $Main)
    $end = (Get-Date).AddSeconds($Wait); while ((Get-Date) -lt $end -and (Get-Process -Id $id -ErrorAction SilentlyContinue)) { Start-Sleep -Milliseconds 400 }; $late = ''; if (Get-Process -Id $id -ErrorAction SilentlyContinue) { $late = 'stopped late'; Stop-Process -Id $id -Force }; Stop-Process -Id $srv.Id -Force -ErrorAction SilentlyContinue
    $x = @(Select-String "$dir\log.txt" -Pattern 'Exception|Shader error' -ErrorAction SilentlyContinue); "$($j[0]): $(@(Get-ChildItem $dir -Recurse | Where-Object { $_.Extension -in ".png", ".jpg" }).Count) pictures, $($x.Count) errors $late"; $x | Select-Object -First 3 | ForEach-Object { '   ' + $_.Line }
  } finally { Exit-Slot $slot }
}
