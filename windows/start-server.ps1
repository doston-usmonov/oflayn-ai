# Qwen4-35B-A3B lokal serveri (faqat shu kompyuterdan ulanadi)
# Sozlamalar settings.json dan olinadi (Oflayn AI dasturi yozadi).
# Server yiqilsa, 15 soniyadan keyin qayta yoqiladi.
$d = $PSScriptRoot
$m = "$env:USERPROFILE\.lmstudio\models\lmstudio-community\Qwen4-35B-A3B-GGUF"
$log = "$d\server.log"
# Vazifa to'xtatilsa, uni ochgan jarayon yopiladi: shunda bu skript ham tugaydi
$parent = $null
try { $parent = Get-Process -Id (Get-CimInstance Win32_Process -Filter "ProcessId=$PID").ParentProcessId -ErrorAction Stop } catch { }
function Exit-IfStopped { if ($parent -and $parent.HasExited) { exit } }
while ($true) {
    $ctx = 65536; $sleep = 1800; $think = 'auto'; $port = 1234; $alias = 'qwen4-35b-a3b'
    $model = "$m\Qwen4-35B-A3B-Q4_K_M.gguf"; $mmproj = "$m\mmproj-Qwen4-35B-A3B-BF16.gguf"
    try {
        $s = Get-Content "$d\settings.json" -Raw -Encoding UTF8 -ErrorAction Stop | ConvertFrom-Json
        if ([int]$s.context -ge 4096) { $ctx = [int]$s.context }
        if ([int]$s.sleepMinutes -gt 0) { $sleep = [int]$s.sleepMinutes * 60 } else { $sleep = -1 }
        if ($s.thinking -eq $false) { $think = 'off' }
        if ([int]$s.port -gt 0) { $port = [int]$s.port }
        if ($s.alias) { $alias = $s.alias }
        if ($s.modelFile) { $model = $s.modelFile; $mmproj = $s.mmprojFile }
    } catch { }
    if (Test-Path $log) { Move-Item $log "$d\server.old.log" -Force -ErrorAction SilentlyContinue }
    & "$d\llama-server.exe" -m $model --mmproj $mmproj --no-mmproj-offload --alias $alias --host 127.0.0.1 --port $port -c $ctx -b 2048 -ub 2048 --cache-ram 2048 --sleep-idle-seconds $sleep --reasoning $think --metrics --log-file $log
    Exit-IfStopped
    Start-Sleep 15
    Exit-IfStopped
}
