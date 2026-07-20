using System.Text;
using Npgsql;

var connStr = @"Host=121.41.237.41;Port=9001;Database=Scutum2;Username=postgres;Password=FDWARE_DB 4006998382;sslmode=prefer;";
await using var conn = new NpgsqlConnection(connStr);
await conn.OpenAsync();

await using (var cmd = new NpgsqlCommand(@"
SELECT c.relname, encode(convert_to(c.relname, 'UTF8'), 'hex')
FROM pg_class c
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname='public' AND c.relkind='r' AND c.relname ILIKE '%template%custom%'", conn))
await using (var r = await cmd.ExecuteReaderAsync())
{
    Console.WriteLine("=== TABLES ===");
    while (await r.ReadAsync())
        Console.WriteLine($""{r.GetString(0)}"" + " | " + r.GetString(1));
}

await using (var cmd = new NpgsqlCommand(@"
SELECT a.attname,
       encode(convert_to(a.attname, 'UTF8'), 'hex'),
       pg_catalog.format_type(a.atttypid, a.atttypmod),
       a.attnotnull,
       pg_get_expr(ad.adbin, ad.adrelid),
       col_description(a.attrelid, a.attnum)
FROM pg_attribute a
JOIN pg_class c ON c.oid = a.attrelid
JOIN pg_namespace n ON n.oid = c.relnamespace
LEFT JOIN pg_attrdef ad ON ad.adrelid = a.attrelid AND ad.adnum = a.attnum
WHERE n.nspname='public' AND c.relname ILIKE '%template%custom%' AND a.attnum > 0 AND NOT a.attisdropped
ORDER BY a.attnum", conn))
await using (var r = await cmd.ExecuteReaderAsync())
{
    Console.WriteLine("=== COLUMNS ===");
    while (await r.ReadAsync())
        Console.WriteLine($""{r.GetString(0)}"" + " | " + r.GetString(1) + " | " + r.GetString(2) + " | notnull=" + r.GetBoolean(3) + " | default=" + (r.IsDBNull(4)?"":r.GetString(4)) + " | comment=" + (r.IsDBNull(5)?"":r.GetString(5)));
}

await using (var cmd = new NpgsqlCommand(@"
SELECT con.conname, pg_get_constraintdef(con.oid)
FROM pg_constraint con
JOIN pg_class c ON c.oid = con.conrelid
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname='public' AND c.relname ILIKE '%template%custom%'", conn))
await using (var r = await cmd.ExecuteReaderAsync())
{
    Console.WriteLine("=== CONSTRAINTS ===");
    while (await r.ReadAsync())
        Console.WriteLine(r.GetString(0) + " | " + r.GetString(1));
}

await using (var cmd = new NpgsqlCommand(@"
SELECT c.relname
FROM pg_class c
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname='public' AND c.relkind='S' AND c.relname ILIKE '%template%custom%'", conn))
await using (var r = await cmd.ExecuteReaderAsync())
{
    Console.WriteLine("=== SEQUENCES ===");
    while (await r.ReadAsync())
        Console.WriteLine(r.GetString(0));
}
