# PowerShell script to fix .csproj file by removing bad Compile entries
# This script finds the .csproj, reads it, removes nested/duplicate Log_in.cs entries, and saves it

$projectPath = "C:\Users\diwas\Downloads\Inventory_Management_System-main\Inventory_Management_System-main\Inventory_Management_System\Inventory_Management_System\Inventory_Management_System.csproj"

# Read the .csproj file
[xml]$csproj = Get-Content -Path $projectPath

# Get the namespace
$ns = $csproj.DocumentElement.NamespaceURI
$nsManager = New-Object System.Xml.XmlNamespaceManager([xml]$csproj.NameTable)
$nsManager.AddNamespace("msbuild", $ns)

# Find all Compile elements
$compileNodes = $csproj.SelectNodes("//msbuild:Compile[@Include]", $nsManager)

Write-Host "Found $($compileNodes.Count) Compile entries"

# Filter out bad entries (those with excessive nesting in the path)
$badNodes = @()
foreach ($node in $compileNodes) {
    $include = $node.GetAttribute("Include")
    
    # Count backslashes - if there are more than 1, it's likely a bad nested path for root-level files
    $backslashCount = ($include -split "\\").Count - 1
    
    # Specifically remove entries that reference triply-nested Log_in.cs paths
    if ($include -like "*Inventory_Management_System*Inventory_Management_System*Inventory_Management_System*Log_in.cs") {
        Write-Host "Removing bad entry: $include"
        $badNodes += $node
    }
}

# Remove the bad nodes
foreach ($badNode in $badNodes) {
    $badNode.ParentNode.RemoveChild($badNode) | Out-Null
}

# Save the modified .csproj
$csproj.Save($projectPath)
Write-Host "Fixed .csproj file. Removed $($badNodes.Count) bad Compile entries."
