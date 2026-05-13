# 检查 .cs 文件是否为 UTF-8（默认要求无 BOM），并列出不符合的文件
# 用于 CI 或本地：不符合时 exit 1
# 用法：powershell -ExecutionPolicy Bypass -File scripts/check-encoding.ps1
# 过渡模式：若仓库中大量为 UTF-8 带 BOM，可设 $StrictNoBom = $false，仅拒绝非 UTF-8
$StrictNoBom = $true   # $false = 允许 UTF-8 带 BOM，只拒绝 UTF-16 等非 UTF-8

$root = $PSScriptRoot
if ($root -eq "") { $root = Split-Path -Parent (Get-Location) }
else { $root = Split-Path -Parent $root }

$csFiles = Get-ChildItem -Path $root -Filter "*.cs" -Recurse -File -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch "\\obj\\|\\bin\\" }

$bad = @()
foreach ($f in $csFiles) {
    $bytes = [System.IO.File]::ReadAllBytes($f.FullName)
    if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) {
        # UTF-8 BOM - 严格模式下视为不符合；过渡模式（$StrictNoBom = $false）下不加入 $bad
        if ($StrictNoBom) { $bad += [PSCustomObject]@{ Path = $f.FullName; Reason = "UTF-8 with BOM" } }
    } elseif ($bytes.Length -ge 2 -and $bytes[0] -eq 0xFF -and $bytes[1] -eq 0xFE) {
        $bad += [PSCustomObject]@{ Path = $f.FullName; Reason = "UTF-16 LE" }
    } elseif ($bytes.Length -ge 2 -and $bytes[0] -eq 0xFE -and $bytes[1] -eq 0xFF) {
        $bad += [PSCustomObject]@{ Path = $f.FullName; Reason = "UTF-16 BE" }
    } else {
        # 无 BOM，尝试按 UTF-8 解码；失败则可能为 GBK 等
        try {
            $null = [System.Text.Encoding]::UTF8.GetString($bytes)
        } catch {
            $bad += [PSCustomObject]@{ Path = $f.FullName; Reason = "Not valid UTF-8 (no BOM)" }
        }
    }
}

if ($bad.Count -gt 0) {
    Write-Host "以下文件编码不符合要求（期望：UTF-8 无 BOM）："
    $bad | ForEach-Object { Write-Host "  $($_.Reason): $($_.Path)" }
    exit 1
}
Write-Host "编码检查通过：所有 .cs 文件为 UTF-8 无 BOM。"
exit 0
