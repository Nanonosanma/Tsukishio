param([string]$PlaynitePath=(Join-Path $env:USERPROFILE 'Pictures\Playnite'))
$ErrorActionPreference='Stop'
$fx="$env:windir\Microsoft.NET\Framework\v4.0.30319"
$f=@('WindowsBase','PresentationCore','PresentationFramework','System.Xaml') | % {if (Test-Path "$fx\WPF\$_.dll"){"/r:$fx\WPF\$_.dll"}else{"/r:$fx\$_.dll"}}
pushd $PSScriptRoot
try{& "$fx\csc.exe" /nologo /target:library /platform:anycpu /codepage:65001 $f "/r:$PlaynitePath\Playnite.SDK.dll" /out:addon\TsukishioCast.dll TsukishioCast.cs Navigator.cs; if($lastExitCode -ne 0){throw 'Cast build failed'}}finally{popd}
