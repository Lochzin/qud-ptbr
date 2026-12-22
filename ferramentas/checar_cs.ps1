# Verificação de compilação local (não substitui o jogo): csc do .NET Framework contra Assembly-CSharp.dll. Uso: powershell -NoProfile -File ferramentas\checar_cs.ps1 extras\Gramatica*.cs
$m = "C:\Program Files (x86)\Steam\steamapps\common\Caves of Qud\CoQ_Data\Managed"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$files = @(); foreach ($a in $args) { $files += (Get-ChildItem $a).FullName }
$refs = @("Assembly-CSharp.dll","UnityEngine.dll","UnityEngine.CoreModule.dll","0Harmony.dll","Unity.TextMeshPro.dll","UnityEngine.UI.dll","UnityEngine.UIModule.dll","UnityEngine.TextRenderingModule.dll","Newtonsoft.Json.dll","netstandard.dll","UnityEngine.InputLegacyModule.dll") | Where-Object { Test-Path (Join-Path $m $_) } | ForEach-Object { "/r:" + (Join-Path $m $_) }
& $csc /nologo /nowarn:1684 /target:library /out:$env:TEMP\ptbr_check.dll /lib:$m @refs @files
