Add-Type -AssemblyName System.Drawing

$sizes    = @(16, 24, 32, 48, 64, 128, 256)
$outPath  = Join-Path $PSScriptRoot "..\icon.ico"

function New-IconBitmap {
    param([int]$size)

    $bmp = New-Object System.Drawing.Bitmap $size, $size
    $g   = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode     = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic

    # Rounded-rect gradient background.
    $rect   = [System.Drawing.Rectangle]::new(0, 0, $size, $size)
    $c1     = [System.Drawing.Color]::FromArgb(59, 130, 246)   # blue
    $c2     = [System.Drawing.Color]::FromArgb(139, 92, 246)   # purple
    $brush  = [System.Drawing.Drawing2D.LinearGradientBrush]::new($rect, $c1, $c2, 135.0)

    $radius = [int][math]::Max(2, $size * 0.22)
    $d      = $radius * 2
    $path   = [System.Drawing.Drawing2D.GraphicsPath]::new()
    $path.AddArc(0, 0, $d, $d, 180, 90)
    $path.AddArc($size - $d, 0, $d, $d, 270, 90)
    $path.AddArc($size - $d, $size - $d, $d, $d, 0, 90)
    $path.AddArc(0, $size - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    $g.FillPath($brush, $path)

    $white = [System.Drawing.Brushes]::White
    $sf    = [System.Drawing.StringFormat]::new()
    $sf.Alignment     = [System.Drawing.StringAlignment]::Center
    $sf.LineAlignment = [System.Drawing.StringAlignment]::Center

    # Single "E" glyph at every size.
    $font = [System.Drawing.Font]::new("Segoe UI", [single]($size * 0.65), [System.Drawing.FontStyle]::Bold)
    $g.DrawString("E", $font, $white, [single]($size / 2), [single]($size / 2), $sf)

    $g.Dispose()
    return $bmp
}

# Render each size to PNG bytes.
$pngBuffers = @()
foreach ($s in $sizes) {
    $bmp = New-IconBitmap -size $s
    $ms  = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngBuffers += ,$ms.ToArray()
    $bmp.Dispose()
    $ms.Dispose()
}

# Write ICONDIR + ICONDIRENTRY[] + image data (PNG for every entry — supported Vista+).
$out = New-Object System.IO.MemoryStream
$bw  = New-Object System.IO.BinaryWriter $out

$bw.Write([uint16]0)               # Reserved
$bw.Write([uint16]1)               # Type: 1 = icon
$bw.Write([uint16]$sizes.Count)    # Image count

$offset = 6 + (16 * $sizes.Count)
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $s    = $sizes[$i]
    $data = $pngBuffers[$i]
    $wb   = if ($s -ge 256) { [byte]0 } else { [byte]$s }
    $hb   = if ($s -ge 256) { [byte]0 } else { [byte]$s }

    $bw.Write([byte]$wb)           # width  (0 means 256)
    $bw.Write([byte]$hb)           # height (0 means 256)
    $bw.Write([byte]0)             # color count
    $bw.Write([byte]0)             # reserved
    $bw.Write([uint16]1)           # color planes
    $bw.Write([uint16]32)          # bits per pixel
    $bw.Write([uint32]$data.Length)
    $bw.Write([uint32]$offset)
    $offset += $data.Length
}
foreach ($data in $pngBuffers) { $bw.Write($data) }
$bw.Flush()

[System.IO.File]::WriteAllBytes($outPath, $out.ToArray())
Write-Host "Wrote $outPath ($([int]$out.Length) bytes)"
$bw.Dispose()
$out.Dispose()
