param(
    [string]$ProjectRoot = (
        Resolve-Path (Join-Path $PSScriptRoot "..\..\..")
    ).Path
)

$ErrorActionPreference = "Stop"
$failures = [System.Collections.Generic.List[string]]::new()

$requiredPaths = @(
    "AGENTS.md",
    "Docs\README.md",
    "Docs\Progress\CurrentState.md",
    "Docs\Architecture\RuntimeArchitecture.md",
    "Docs\Validation\BisonBasinValidationReport.md",
    "Assets\GeyserGardens\Scripts\Runtime\Core\ParkSimulation.cs",
    "Assets\GeyserGardens\Tests\EditMode\ParkSimulationTests.cs",
    "Assets\GeyserGardens\Tests\PlayMode\BisonBasinPlayModeTests.cs",
    "ProjectSettings\ProjectVersion.txt"
)

foreach ($relativePath in $requiredPaths) {
    $fullPath = Join-Path $ProjectRoot $relativePath
    if (-not (Test-Path -LiteralPath $fullPath)) {
        $failures.Add("Missing required path: $relativePath")
    }
}

$sourceRoot = Join-Path $ProjectRoot "Assets\GeyserGardens"
$csharpFiles = @(
    Get-ChildItem -LiteralPath $sourceRoot -Recurse -Filter "*.cs" -File
)

foreach ($file in $csharpFiles) {
    $matches = Select-String -LiteralPath $file.FullName -Pattern "[ `t]+$"
    foreach ($match in $matches) {
        $relative = $file.FullName.Substring($ProjectRoot.Length + 1)
        $failures.Add("Trailing whitespace: ${relative}:$($match.LineNumber)")
    }
}

$skillFiles = @(
    Get-ChildItem -LiteralPath (Join-Path $ProjectRoot "Skills") `
        -Recurse -Filter "SKILL.md" -File
)

foreach ($skillFile in $skillFiles) {
    $placeholder = Select-String -LiteralPath $skillFile.FullName `
        -Pattern "\[TODO:"
    if ($placeholder) {
        $relative = $skillFile.FullName.Substring($ProjectRoot.Length + 1)
        $failures.Add("Unresolved skill placeholder: $relative")
    }
}

$versionFile = Join-Path $ProjectRoot "ProjectSettings\ProjectVersion.txt"
if (Test-Path -LiteralPath $versionFile) {
    $version = (
        Select-String -LiteralPath $versionFile -Pattern "^m_EditorVersion:"
    ).Line
    Write-Output $version
}

Write-Output "First-party C# files checked: $($csharpFiles.Count)"
Write-Output "Skill entrypoints checked: $($skillFiles.Count)"

if ($failures.Count -gt 0) {
    $failures | ForEach-Object { Write-Error $_ }
    exit 1
}

Write-Output "Repository static gate passed."
