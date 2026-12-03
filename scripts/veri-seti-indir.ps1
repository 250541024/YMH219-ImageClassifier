<#
.SYNOPSIS
    Fruits-360 veri setinden 4 meyve sınıfının küçük bir alt kümesini indirir.

.DESCRIPTION
    Kaynak: https://github.com/fruits-360/fruits-360-100x100 (Mihai Oltean, CC BY-SA 4.0)
    Görüntüler 100x100 piksel, beyaz arka planlıdır. Her sınıftan eğitim ve test
    klasörlerine eşit aralıklarla seçilmiş dosyalar indirilir:

        dataset\train\<Etiket>\*.jpg
        dataset\test\<Etiket>\*.jpg

    dataset\ klasörü .gitignore ile depo dışında tutulur.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\veri-seti-indir.ps1
    powershell -ExecutionPolicy Bypass -File scripts\veri-seti-indir.ps1 -EgitimSayisi 200 -TestSayisi 60
#>
param(
    [int]$EgitimSayisi = 150,   # Sınıf başına eğitim görüntüsü
    [int]$TestSayisi = 50       # Sınıf başına test görüntüsü
)

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

# Fruits-360 klasör adı -> uygulamada görünecek etiket
$siniflar = [ordered]@{
    'Apple Red 1'  = 'Elma'
    'Banana 1'     = 'Muz'
    'Orange 1'     = 'Portakal'
    'Strawberry 1' = 'Çilek'
}

$depo = 'fruits-360/fruits-360-100x100'
$kok = Join-Path (Split-Path $PSScriptRoot -Parent) 'dataset'
$istemci = New-Object System.Net.WebClient

function Get-DosyaListesi([string]$klasor) {
    # GitHub içerik API'si bir klasördeki en fazla 1000 dosyayı listeler (sınıflar bundan küçük)
    $yol = [Uri]::EscapeDataString($klasor).Replace('%2F', '/')
    $istemci.Headers['User-Agent'] = 'YMH219-ImageClassifier'  # WebClient başlıkları her istekten sonra sıfırlar; API User-Agent ister
    $json = $istemci.DownloadString("https://api.github.com/repos/$depo/contents/$yol")
    $dosyalar = ConvertFrom-Json $json | Where-Object { $_.type -eq 'file' -and $_.name -like '*.jpg' }
    return @($dosyalar | Sort-Object name)
}

function Select-EsitAralikli($liste, [int]$adet) {
    # Döndürülmüş (r_, r2_) ve normal görüntüler karışık gelsin diye tüm listeye yayarak seçilir
    if ($liste.Count -le $adet) { return $liste }
    $adim = $liste.Count / $adet
    return @(for ($i = 0; $i -lt $adet; $i++) { $liste[[int][Math]::Floor($i * $adim)] })
}

$toplam = 0
foreach ($kaynak in $siniflar.Keys) {
    $etiket = $siniflar[$kaynak]
    foreach ($bolum in @(@{ Kaynak = 'Training'; Hedef = 'train'; Adet = $EgitimSayisi },
                         @{ Kaynak = 'Test';     Hedef = 'test';  Adet = $TestSayisi })) {
        $hedefKlasor = Join-Path $kok (Join-Path $bolum.Hedef $etiket)
        New-Item -ItemType Directory -Force -Path $hedefKlasor | Out-Null

        $secilen = Select-EsitAralikli (Get-DosyaListesi "$($bolum.Kaynak)/$kaynak") $bolum.Adet
        $indirilen = 0
        foreach ($dosya in $secilen) {
            $hedef = Join-Path $hedefKlasor $dosya.name
            if (-not (Test-Path $hedef)) {
                $istemci.DownloadFile($dosya.download_url, $hedef)
            }
            $indirilen++
        }
        $toplam += $indirilen
        Write-Host ("{0,-9} {1,-5}: {2} görüntü  ({3}/{4})" -f $etiket, $bolum.Hedef, $indirilen, $bolum.Kaynak, $kaynak)
    }
}

Write-Host ""
Write-Host "Toplam $toplam görüntü hazır: $kok"
Write-Host "Kaynak: Fruits-360, Mihai Oltean (CC BY-SA 4.0) - https://github.com/$depo"
