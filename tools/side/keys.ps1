# keys.ps1 -Out folder [-View 2] [-NoBuild] [-Game folder]: plays the captured Nexus on a desktop nobody sees and presses real keys there (window messages, not made-up GUI events), then prints what the game made of them and the packets it sent (5 is a chat line).
# The keys: Enter, "hi", Enter (sends), W for a second (walks), Enter, Enter (opened and shut empty), W again.
param([Parameter(Mandatory)][string]$Out, [int]$View = 2, [string]$Capture = 'capture', [int]$Connection = 64206, [string]$Game, [switch]$NoBuild)
. "$PSScriptRoot\lib.ps1"; New-Item -ItemType Directory -Force $Out | Out-Null; $Out = (Resolve-Path $Out).Path; if ($Game) { $NoBuild = $true } else { $Game = "$Root\_local\game" }
if (-not $NoBuild) { $none = "$Out\none.txt"; '' | Set-Content $none -Encoding ascii; $b = @(& "$PSScriptRoot\play.ps1" -Jobs $none -Out $Out); if ($b -match ' error ') { $b; exit 1 } }
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Threading;
public static class Keys {
 [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct SI { public int cb; public string r, desk, title; public int x,y,w,h,cx,cy,fill,flags; public short show, r2; public IntPtr r3,i,o,e; }
 [StructLayout(LayoutKind.Sequential)] struct PI { public IntPtr p,t; public int pid,tid; }
 [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr CreateDesktopW(string n, IntPtr a, IntPtr b, int f, uint acc, IntPtr s);
 [DllImport("user32.dll", SetLastError=true)] static extern bool SetThreadDesktop(IntPtr d);
 delegate bool Each(IntPtr w, IntPtr l);
 [DllImport("user32.dll")] static extern bool EnumDesktopWindows(IntPtr d, Each e, IntPtr l);
 [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr w, out int pid);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
 [DllImport("user32.dll", SetLastError=true)] static extern bool PostMessageW(IntPtr w, int m, IntPtr a, IntPtr b);
 [DllImport("user32.dll")] static extern uint MapVirtualKeyW(uint c, uint t);
 [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern bool CreateProcessW(string app, System.Text.StringBuilder cmd, IntPtr a, IntPtr b, bool inh, int fl, IntPtr env, string dir, ref SI si, out PI pi);
 static IntPtr d;
 public static int Run(string cmd, string dir) { d = CreateDesktopW("rotftest", IntPtr.Zero, IntPtr.Zero, 0, 0x10000000, IntPtr.Zero); if (d==IntPtr.Zero) throw new Exception("desk "+Marshal.GetLastWin32Error());
  var si = new SI(); si.cb = Marshal.SizeOf(typeof(SI)); si.desk = "rotftest"; PI pi; if (!CreateProcessW(null, new System.Text.StringBuilder(cmd), IntPtr.Zero, IntPtr.Zero, false, 0, IntPtr.Zero, dir, ref si, out pi)) throw new Exception("proc "+Marshal.GetLastWin32Error()); return pi.pid; }
 // "0D:80" presses Enter for 80 ms, "-500" waits
 public static string Press(int pid, string script) { string said = ""; var t = new Thread(() => { try {
   if (!SetThreadDesktop(d)) { said = "desktop " + Marshal.GetLastWin32Error(); return; }
   IntPtr win = IntPtr.Zero; EnumDesktopWindows(d, (w, l) => { int p; GetWindowThreadProcessId(w, out p); if (p == pid && IsWindowVisible(w)) win = w; return true; }, IntPtr.Zero); if (win == IntPtr.Zero) { said = "no window"; return; }
   foreach (string s in script.Split(' ')) { if (s[0] == '-') { Thread.Sleep(int.Parse(s.Substring(1))); continue; }
     var k = s.Split(':'); int vk = Convert.ToInt32(k[0], 16); long scan = (long)MapVirtualKeyW((uint)vk, 0) << 16;
     if (!PostMessageW(win, 0x100, (IntPtr)vk, (IntPtr)(scan | 1))) said += "refused " + Marshal.GetLastWin32Error() + " "; Thread.Sleep(int.Parse(k[1])); PostMessageW(win, 0x101, (IntPtr)vk, (IntPtr)(scan | 0xC0000001L)); }
  } catch (Exception e) { said = e.Message; } }); t.Start(); t.Join(); return said; } }
'@
$slot = Enter-Slot 'Client' $Clients; $id = 0; $srv = $null
try {
  $p = Get-Random -Minimum 20000 -Maximum 29000; $log = "$Out\log.txt"; Remove-Item $log -ErrorAction SilentlyContinue
  $srv = Start-Process python -ArgumentList "-I -u C:\temp\rotf-reborn-port\tools\replay_server.py $Capture.frames $Connection $p --http $($p + 10000)" -WorkingDirectory $Main -WindowStyle Hidden -PassThru -RedirectStandardOutput "$Out\server.txt"
  $id = [Keys]::Run("`"$game\RotfExalted.exe`" -replay -socialdemo keys -view $View -port $p -store `"$Root\_local\store`" -optionsfile `"$Out\options.json`" -logFile `"$log`" -screen-fullscreen 0 -screen-width 1280 -screen-height 720", $Main)
  $end = (Get-Date).AddSeconds(60); while ((Get-Date) -lt $end -and -not ((Test-Path $log) -and (Select-String $log -Pattern '^Entered ' -Quiet))) { Start-Sleep -Milliseconds 300 }; Start-Sleep 5
  [Keys]::Press($id, '0D:80 -400 48:60 -60 49:60 -200 0D:120 -600 57:1000 -400 0D:80 -400 0D:120 -600 57:1000 -500'); Start-Sleep 1
  Stop-Process -Id $id -Force; Start-Sleep 5 # the server counts what it got once the line is dead
  Select-String $log -Pattern '^keys: |Exception' | ForEach-Object Line; Select-String "$Out\server.txt" -Pattern 'client packets' | ForEach-Object Line
} finally { if ($id -and (Get-Process -Id $id -ErrorAction SilentlyContinue)) { Stop-Process -Id $id -Force }; if ($srv) { taskkill /F /T /PID $srv.Id | Out-Null }; Exit-Slot $slot }
