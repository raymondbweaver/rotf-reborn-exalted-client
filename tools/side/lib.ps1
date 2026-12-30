# Slots that all sessions on this PC share: whoever wants one waits. A slot comes back by itself when its script ends, however it ends.
function Enter-Slot([string]$Name, [int]$Many) {
  $all = 0..($Many - 1) | ForEach-Object { New-Object System.Threading.Mutex($false, "Global\Rotf$Name$_") }
  while ($true) { try { $i = [System.Threading.WaitHandle]::WaitAny([System.Threading.WaitHandle[]]$all); return $all[$i] } catch [System.Threading.AbandonedMutexException] { return $all[$_.Exception.MutexIndex] } }
}
function Exit-Slot($Slot) { try { $Slot.ReleaseMutex() } catch { } }
$Clients = 2; $Photos = 5   # game clients (2.5 GB each) and photo runs at once on the whole PC
$Root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path; $Main = 'C:\temp\rotf-reborn-port\_local'; $env:MSBUILDDISABLENODEREUSE = '1'; $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
