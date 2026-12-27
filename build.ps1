$ErrorActionPreference='Stop'
$root=$PSScriptRoot; $dist=Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null
$payload=Join-Path $dist ('payload-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $payload | Out-Null
$csc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if(!(Test-Path -LiteralPath $csc)){throw 'Compilador .NET Framework não encontrado.'}
& $csc /nologo /target:winexe /platform:x64 /optimize+ /utf8output /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.Management.dll "/out:$payload\Configurador.exe" (Get-ChildItem -LiteralPath "$root\src" -Filter '*.cs').FullName
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar o configurador'}
Copy-Item -LiteralPath "$root\README.md" -Destination "$payload\LEIA-ME.md"
$lines=Get-ChildItem -LiteralPath $payload -Recurse -File | Sort-Object FullName | ForEach-Object { "$((Get-FileHash -LiteralPath $_.FullName).Hash)  $($_.FullName.Substring($payload.Length+1))" }
[IO.File]::WriteAllLines("$payload\manifest.sha256",[string[]]$lines,[Text.UTF8Encoding]::new($false))
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=Join-Path $dist ('payload-'+[Guid]::NewGuid().ToString('N')+'.zip')
[IO.Compression.ZipFile]::CreateFromDirectory($payload,$zip,[IO.Compression.CompressionLevel]::Optimal,$false)
$exe="$dist\Configurador-2.1.7-Setup.exe"
& $csc /nologo /target:winexe /platform:x64 /optimize+ /utf8output /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.IO.Compression.dll /r:Microsoft.CSharp.dll "/resource:$zip,payload.zip" "/out:$exe" "$root\Setup.cs"
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar o instalador'}
(Get-FileHash -LiteralPath $exe).Hash + '  ' + [IO.Path]::GetFileName($exe) | Set-Content -LiteralPath "$dist\SHA256.txt" -Encoding ASCII
Write-Output $exe