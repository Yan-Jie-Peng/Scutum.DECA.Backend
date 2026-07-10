$repoRoot = "d:\Code\Scutum\Scutum.DECA\Scutum.DECA.Backend"
$project = Join-Path $repoRoot "Scutum.Data.Models"
$appsettingsPath = Join-Path $repoRoot "Scutum.Api\appsettings.Development.json"
$appsettingsContent = Get-Content $appsettingsPath -Raw
if ($appsettingsContent -notmatch '"RdbmsConnectionString"\s*:\s*"([^"]+)"') {
    Write-Error "RdbmsConnectionString not found in $appsettingsPath"
    exit 1
}
$conn = $Matches[1]
Write-Host "Using RdbmsConnectionString from appsettings.Development.json"
$csproj = Join-Path $project "Scutum.Data.Models.csproj"

Write-Host "Cleaning ..."
if (Test-Path (Join-Path $project "Models")) {
    Remove-Item (Join-Path $project "Models") -Recurse -Force
}
Get-ChildItem $project -Filter "*.cs" -File | Remove-Item -Force

Write-Host "Scaffolding (public schema only) ..."
dotnet ef dbcontext scaffold $conn Npgsql.EntityFrameworkCore.PostgreSQL `
    --project $csproj `
    --startup-project $csproj `
    --output-dir . `
    --context ScutumContext `
    --context-dir . `
    --schema public `
    --force `
    --no-pluralize `
    --use-database-names `
    --no-onconfiguring

if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$contextPath = Join-Path $project "ScutumContext.cs"
$content = [System.IO.File]::ReadAllText($contextPath)

$content = [regex]::Replace(
    $content,
    'public ScutumContext\(DbContextOptions<ScutumContext> options\)\s*:\s*base\(options\)\s*\{\s*\}',
@'
private readonly string _ConnectionString;

    public ScutumContext(string connectionString)
    {
        _ConnectionString = connectionString;
    }

    [ActivatorUtilitiesConstructor]
    public ScutumContext(DbContextOptions<ScutumContext> options)
        : base(options)
    {
    }
'@)

$onConfiguring = @'

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(_ConnectionString);
            optionsBuilder.UseLazyLoadingProxies();
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
        base.OnConfiguring(optionsBuilder);
    }

'@

$content = [regex]::Replace(
    $content,
    '(\s+public virtual DbSet<ts_tag_orig> ts_tag_orig \{ get; set; \})',
    "`$1$onConfiguring")

$content = [regex]::Replace(
    $content,
    'partial void OnModelCreatingPartial\(ModelBuilder modelBuilder\);\s*\}',
@'
partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public void NoLock()
    {
        base.Database.ExecuteSqlRaw("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
    }

    public void WithLock()
    {
        base.Database.ExecuteSqlRaw("SET TRANSACTION ISOLATION LEVEL READ COMMITTED;");
    }
}
'@)

[System.IO.File]::WriteAllText($contextPath, $content)

$content = [System.IO.File]::ReadAllText($contextPath)
if ($content -notmatch 'using Microsoft\.Extensions\.DependencyInjection;') {
    $content = $content -replace '(using Microsoft\.EntityFrameworkCore;)', "`$1`r`nusing Microsoft.Extensions.DependencyInjection;"
    [System.IO.File]::WriteAllText($contextPath, $content)
}

$missing = @()
foreach ($name in @('A_Sheet1')) {
    if (-not (Test-Path (Join-Path $project "$name.cs"))) {
        $missing += $name
    }
}

if ($missing.Count -gt 0) {
    Write-Host "Removing missing entity mappings: $($missing -join ', ')"
    foreach ($name in $missing) {
        $content = [System.IO.File]::ReadAllText($contextPath)
        $content = [regex]::Replace($content, "\s*public virtual DbSet<$name> $name \{ get; set; \}\r?\n", "`n")
        $content = [regex]::Replace($content, "(?s)\s*modelBuilder\.Entity<$name>\(entity =>\s*\{.*?\}\);\r?\n", "`n")
        [System.IO.File]::WriteAllText($contextPath, $content)
    }
}

# WorkCenterAgg.PerformanceRate 列名若含零宽字符，映射到标准属性名
$wcAggPath = Join-Path $project "WorkCenterAgg.cs"
if (Test-Path $wcAggPath) {
    $wc = [System.IO.File]::ReadAllText($wcAggPath)
    if ($wc -match 'public decimal PerformanceRate[\u200B\uFEFF]') {
        if ($wc -notmatch 'using System\.ComponentModel\.DataAnnotations\.Schema;') {
            $wc = $wc -replace '(using System\.Collections\.Generic;)', "`$1`r`nusing System.ComponentModel.DataAnnotations.Schema;"
        }
        $zwsp = [char]0x200B
        $columnName = "PerformanceRate$zwsp"
        $wc = [regex]::Replace($wc, 'public decimal PerformanceRate[\u200B\uFEFF]\s*\{ get; set; \}', "[Column(`"$columnName`")]`r`n    public decimal PerformanceRate { get; set; }")
        [System.IO.File]::WriteAllText($wcAggPath, $wc)
        Write-Host "Fixed WorkCenterAgg.PerformanceRate zero-width column mapping"

        $content = [System.IO.File]::ReadAllText($contextPath)
        if ($content -match 'entity\.Property\(e => e\.PerformanceRate[\u200B\uFEFF]\)') {
            $content = [regex]::Replace(
                $content,
                'entity\.Property\(e => e\.PerformanceRate[\u200B\uFEFF]\)\s*\r?\n\s*\.HasPrecision\(18, 6\)',
@"
entity.Property(e => e.PerformanceRate)
                .HasColumnName(`"$columnName`")
                .HasPrecision(18, 6)
"@)
            [System.IO.File]::WriteAllText($contextPath, $content)
            Write-Host "Fixed ScutumContext WorkCenterAgg.PerformanceRate mapping"
        }
    }
}

$count = (Get-ChildItem $project -Filter "*.cs" -File).Count
Write-Host "Done. $count files in project root."
