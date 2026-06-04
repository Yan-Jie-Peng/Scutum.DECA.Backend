$projectRoot = "d:\Code\Scutum\Scutum.DECA\Scutum.DECA.Backend\Scutum.Data.Models"
$modelsDir = Join-Path $projectRoot "Models"
$contextSrc = Join-Path $modelsDir "ScutumContext.cs"
$contextDst = Join-Path $projectRoot "ScutumContext.cs"

Write-Host "Fixing namespaces in Models/*.cs ..."
Get-ChildItem $modelsDir -Filter "*.cs" | Where-Object { $_.Name -ne "ScutumContext.cs" } | ForEach-Object {
    $content = [System.IO.File]::ReadAllText($_.FullName)
    $content = $content.Replace("namespace Scutum.Data.Models.Models;", "namespace Scutum.Data.Models;")
    [System.IO.File]::WriteAllText($_.FullName, $content)
}

Write-Host "Merging ScutumContext ..."
$content = [System.IO.File]::ReadAllText($contextSrc)
$content = $content.Replace("namespace Scutum.Data.Models.Models;", "namespace Scutum.Data.Models;")

$content = [regex]::Replace(
    $content,
    'public ScutumContext\(\)\s*\{\s*\}\s*public ScutumContext\(DbContextOptions<ScutumContext> options\)\s*:\s*base\(options\)\s*\{\s*\}',
@'
private readonly string _ConnectionString;

    public ScutumContext(string connectionString)
    {
        _ConnectionString = connectionString;
    }

    public ScutumContext(DbContextOptions<ScutumContext> options)
        : base(options)
    {
    }
'@)

$content = [regex]::Replace(
    $content,
    '#warning To protect potentially sensitive information in your connection string.*?;\s*',
    '')

$content = [regex]::Replace(
    $content,
    'protected override void OnConfiguring\(DbContextOptionsBuilder optionsBuilder\)\s*=>\s*optionsBuilder\.UseNpgsql\("[^"]+"\);',
@'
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
'@)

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

[System.IO.File]::WriteAllText($contextDst, $content)

Write-Host "Removing old root entity files ..."
Get-ChildItem $projectRoot -Filter "*.cs" -File | Where-Object { $_.Name -ne "ScutumContext.cs" } | ForEach-Object {
    Remove-Item $_.FullName -Force
    Write-Host "  deleted $($_.Name)"
}

Write-Host "Removing Models/ScutumContext.cs ..."
Remove-Item $contextSrc -Force

Write-Host "Done."
