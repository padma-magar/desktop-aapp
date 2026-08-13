# AUTOMATIC .CSPROJ FIX SCRIPT
# Run this in PowerShell as Administrator

$csprojPath = "C:\Users\diwas\Downloads\Inventory_Management_System-main\Inventory_Management_System-main\Inventory_Management_System\Inventory_Management_System\Inventory_Management_System.csproj"

if (-not (Test-Path $csprojPath)) {
    Write-Error "CSPROJ file not found at: $csprojPath"
    exit 1
}

Write-Host "Reading .csproj file..." -ForegroundColor Green
[xml]$xml = Get-Content -Path $csprojPath

# Get namespace
$ns = $xml.DocumentElement.NamespaceURI
$nsm = New-Object System.Xml.XmlNamespaceManager($xml.NameTable)
$nsm.AddNamespace("msbuild", $ns)

# Find all Compile elements
$allCompiles = $xml.SelectNodes("//msbuild:Compile", $nsm)
Write-Host "Found $($allCompiles.Count) total Compile entries" -ForegroundColor Cyan

# Identify bad entries
$badEntries = @()
foreach ($compile in $allCompiles) {
    $include = $compile.GetAttribute("Include")
    
    # Remove entries with excessive nesting (more than 1 folder level)
    if ($include -match "Inventory_Management_System\\Inventory_Management_System\\Inventory_Management_System") {
        $badEntries += $compile
        Write-Host "FOUND BAD ENTRY: $include" -ForegroundColor Yellow
    }
    
    # Remove malformed files like ".cs"
    if ($include -eq ".cs" -or $include -eq "\.cs") {
        $badEntries += $compile
        Write-Host "FOUND MALFORMED FILE: $include" -ForegroundColor Yellow
    }
}

Write-Host "Total bad entries found: $($badEntries.Count)" -ForegroundColor Cyan

# Remove bad entries
foreach ($badEntry in $badEntries) {
    $include = $badEntry.GetAttribute("Include")
    $badEntry.ParentNode.RemoveChild($badEntry) | Out-Null
    Write-Host "Removed: $include" -ForegroundColor Red
}

# Backup original
$backup = "$csprojPath.backup"
Copy-Item $csprojPath $backup
Write-Host "Backup created: $backup" -ForegroundColor Green

# Save fixed XML
$xml.Save($csprojPath)
Write-Host "CSPROJ file updated and saved!" -ForegroundColor Green

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Close Visual Studio completely"
Write-Host "2. Reopen the project"
Write-Host "3. Build > Clean Solution"
Write-Host "4. Build > Rebuild Solution"
Write-Host ""
