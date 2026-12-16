[CmdletBinding()]
param(
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$localApp = [Environment]::GetFolderPath('LocalApplicationData')
$targets = @(
    (Join-Path $localApp 'DemoQuanLyNhanSuLite')
) | Where-Object { Test-Path -LiteralPath $_ }

if ($targets.Count -eq 0) {
    Write-Host "Khong co du lieu cuc bo tai: $(Join-Path $localApp 'DemoQuanLyNhanSuLite')"
    Write-Host 'Phan mem Lite da o trang thai moi tinh.'
    exit 0
}

$running = Get-Process -Name 'DemoQuanLyNhanSuLite' -ErrorAction SilentlyContinue
if ($running) {
    throw 'Hay dong cua so Demo Quan ly nhan su Lite truoc khi lam sach du lieu.'
}

if (!$Force) {
    Write-Host "Thao tac nay se xoa toan bo cau hinh dang nhap, phien Google va kho du lieu ngoai tuyen ban Lite tai:" -ForegroundColor Yellow
    foreach ($dir in $targets) { Write-Host "  $dir" }
    Write-Host "(Du lieu tren Google Sheets/Drive va ban day du KHONG bi anh huong.)"
    $answer = Read-Host 'Nhap YES de xac nhan lam sach'
    if ($answer -ne 'YES') {
        Write-Host 'Da huy thao tac.'
        exit 0
    }
}

foreach ($dir in $targets) {
    Remove-Item -LiteralPath $dir -Recurse -Force
    Write-Host "Da lam sach toan bo du lieu tai $dir."
}
Write-Host 'Mo DemoQuanLyNhanSuLite.exe de thiet lap lai nhu moi.'
