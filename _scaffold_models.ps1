$project = "d:\Code\Scutum\Scutum.DECA\Scutum.DECA.Backend\Scutum.Data.Models"
$conn = "Host=121.41.237.41;Port=9001;Database=Scutum2;Username=postgres;Password=FDWARE_DB 4006998382"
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

$count = (Get-ChildItem $project -Filter "*.cs" -File).Count
Write-Host "Done. $count files in project root."
