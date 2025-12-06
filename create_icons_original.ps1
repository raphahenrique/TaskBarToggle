# Script para criar ícones básicos para o TaskbarToggle
# Este script cria dois ícones .ico simples

Add-Type -AssemblyName System.Drawing

function Create-Icon {
    param(
        [string]$OutputPath,
        [System.Drawing.Color]$BackgroundColor,
        [string]$Text,
        [System.Drawing.Color]$TextColor
    )
    
    $size = 32
    $bitmap = New-Object System.Drawing.Bitmap($size, $size)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    
    # Habilita anti-aliasing
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAlias
    
    # Desenha o fundo (círculo)
    $brush = New-Object System.Drawing.SolidBrush($BackgroundColor)
    $graphics.FillEllipse($brush, 2, 2, $size - 4, $size - 4)
    
    # Desenha o texto
    $font = New-Object System.Drawing.Font("Arial", 16, [System.Drawing.FontStyle]::Bold)
    $textBrush = New-Object System.Drawing.SolidBrush($TextColor)
    $format = New-Object System.Drawing.StringFormat
    $format.Alignment = [System.Drawing.StringAlignment]::Center
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center
    
    $rect = New-Object System.Drawing.RectangleF(0, 0, $size, $size)
    $graphics.DrawString($Text, $font, $textBrush, $rect, $format)
    
    # Salva como PNG temporário
    $tempPng = [System.IO.Path]::GetTempFileName() + ".png"
    $bitmap.Save($tempPng, [System.Drawing.Imaging.ImageFormat]::Png)
    
    # Converte PNG para ICO
    $icon = [System.Drawing.Icon]::FromHandle($bitmap.GetHicon())
    $fileStream = [System.IO.File]::Create($OutputPath)
    $icon.Save($fileStream)
    $fileStream.Close()
    
    # Limpeza
    $graphics.Dispose()
    $bitmap.Dispose()
    $brush.Dispose()
    $textBrush.Dispose()
    $font.Dispose()
    
    Remove-Item $tempPng -ErrorAction SilentlyContinue
    
    Write-Host "Ícone criado: $OutputPath"
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Cria icon_show.ico (azul - taskbar sempre visível)
Create-Icon -OutputPath (Join-Path $scriptDir "icon_show.ico") `
            -BackgroundColor ([System.Drawing.Color]::FromArgb(0, 120, 215)) `
            -Text "▬" `
            -TextColor ([System.Drawing.Color]::White)

# Cria icon_hide.ico (laranja - taskbar oculta)
Create-Icon -OutputPath (Join-Path $scriptDir "icon_hide.ico") `
            -BackgroundColor ([System.Drawing.Color]::FromArgb(255, 140, 0)) `
            -Text "▼" `
            -TextColor ([System.Drawing.Color]::White)

Write-Host "`nIcones criados com sucesso!"
Write-Host "icon_show.ico - Azul com simbolo de barra (taskbar visivel)"
Write-Host "icon_hide.ico - Laranja com seta para baixo (taskbar oculta)"
