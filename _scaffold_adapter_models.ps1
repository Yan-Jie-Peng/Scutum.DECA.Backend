$project = "d:\Code\Scutum\Scutum.DECA\Scutum.DECA.Backend\Scutum.AdapterDb"
$modelsDir = Join-Path $project "Models"
$tempDir = "d:\Code\Scutum\Scutum.DECA\Scutum.DECA.Backend\_adapter_scaffold_temp"
$conn = "Host=192.168.76.121;Port=5432;Database=AdapterDb;Username=postgres;Password=FDWARE_DB 4006998382;sslmode=allow;"
$startup = "d:\Code\Scutum\Scutum.DECA\Scutum.DECA.Backend\Scutum.Data.Models\Scutum.Data.Models.csproj"
$csproj = Join-Path $project "Scutum.AdapterDb.csproj"

$preserve = @("IAdapterRecord.cs", "AdapterRecordBase.cs")
$baseProps = @("Id", "RcdTimestamp", "RcdStatus", "RcdInfo")

Write-Host "Scaffolding AdapterDb to temp ..."
if (Test-Path $tempDir) { Remove-Item $tempDir -Recurse -Force }
New-Item -ItemType Directory -Path $tempDir | Out-Null

dotnet ef dbcontext scaffold $conn Npgsql.EntityFrameworkCore.PostgreSQL `
    --project $startup `
    --startup-project $startup `
    --output-dir $tempDir `
    --context AdapterDbContextScaffold `
    --context-dir $tempDir `
    --schema public `
    --force `
    --no-pluralize `
    --use-database-names `
    --no-onconfiguring

if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Generating Models ..."
$generated = Get-ChildItem $tempDir -Filter "*.cs" -File | Where-Object { $_.Name -notlike "*Context*" }

foreach ($file in $generated) {
    $raw = [System.IO.File]::ReadAllText($file.FullName)
    $className = [regex]::Match($raw, 'public partial class (\w+)').Groups[1].Value
    if (-not $className) { continue }

    $summary = ""
    if ($raw -match '(?s)/// <summary>\s*(.*?)\s*</summary>\s*public partial class') {
        $summary = ($Matches[1] -replace '\s+', ' ').Trim()
        $summary = $summary -replace 'ERP-&gt;', 'ERP->' -replace 'MES-&gt;', 'MES->'
    }

    $props = [regex]::Matches($raw, '(?s)(///.*?\r?\n)*\s*public\s+([\w\<\>\?]+)\s+(\w+)\s*\{\s*get;\s*set;\s*\}')
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.AppendLine("namespace Scutum.AdapterDb.Models;")
    [void]$sb.AppendLine()
    if ($summary) {
        [void]$sb.AppendLine("/// <summary>")
        [void]$sb.AppendLine("/// $summary")
        [void]$sb.AppendLine("/// </summary>")
    }
    [void]$sb.AppendLine("public class $className : AdapterRecordBase")
    [void]$sb.AppendLine("{")

    foreach ($m in $props) {
        $propName = $m.Groups[3].Value
        if ($baseProps -contains $propName) { continue }

        $propType = $m.Groups[2].Value
        $commentBlock = $m.Groups[1].Value.Trim()
        if ($commentBlock) {
            foreach ($line in ($commentBlock -split "`r?`n")) {
                $trimmed = $line.TrimEnd()
                if ($trimmed.Trim().Length -gt 0) {
                    [void]$sb.AppendLine("    $trimmed".TrimEnd())
                }
            }
        }
        $init = if ($propType -eq "string") { " = string.Empty;" } else { "" }
        [void]$sb.AppendLine("    public $propType $propName { get; set; }$init")
    }

    [void]$sb.AppendLine("}")
    [void]$sb.AppendLine()

    $outPath = Join-Path $modelsDir "$className.cs"
    [System.IO.File]::WriteAllText($outPath, $sb.ToString().TrimEnd() + "`r`n")
    Write-Host "  $className.cs"
}

Remove-Item $tempDir -Recurse -Force
$count = (Get-ChildItem $modelsDir -Filter "*.cs" -File).Count
Write-Host "Done. $count files in Models (preserved: $($preserve -join ', '))."
