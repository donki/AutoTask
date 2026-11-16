<#
.SYNOPSIS
    Rehace las capturas de la ficha de la Microsoft Store (1600x900, español e ingles) en
    store\microsoft\capturas\<idioma>\.
.DESCRIPTION
    Corre la prueba StoreShots (tests\AutoTask.Tests\StoreShots.cs): las ventanas de verdad con una
    macro inventada, encubiertas por DWM y sin activarse (no roba el foco ni se ve nada), capturadas
    con PrintWindow y compuestas sobre el fondo con su titulo. No graba ni reproduce nada.
.EXAMPLE
    .\tools\capturas-store.ps1
#>
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$salida = Join-Path $raiz 'store\microsoft\capturas'
$pruebas = Join-Path $raiz 'tests\AutoTask.Tests'
dotnet build $pruebas -c Debug -m:1 -nodeReuse:false -v q --nologo
if ($LASTEXITCODE -ne 0) { throw 'Ha fallado la compilacion de las pruebas.' }
$env:AUTOTASK_STORE_SHOTS = $salida
try {
    dotnet test $pruebas --no-build --filter 'FullyQualifiedName~StoreShots' --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Han fallado las capturas.' }
}
finally {
    Remove-Item Env:\AUTOTASK_STORE_SHOTS
}
Get-ChildItem $salida -Recurse -Filter *.png | ForEach-Object { $_.FullName.Substring($raiz.Length + 1) }
