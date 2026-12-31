Add-Type -AssemblyName System.Drawing
[void][IO.Directory]::CreateDirectory("$PSScriptRoot\assets")
$sizes=16,20,24,32,40,48,64,96,128,256
$images=@()
foreach($n in $sizes){
 $b=New-Object Drawing.Bitmap 512,512
 $g=[Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias'
 $path=New-Object Drawing.Drawing2D.GraphicsPath
 foreach($corner in @(@(4,4,180),@(308,4,270),@(308,308,0),@(4,308,90))){
  $path.AddArc($corner[0],$corner[1],200,200,$corner[2],90)
 }
 $path.CloseFigure()
 $rect=[Drawing.Rectangle]::new(0,0,512,512)
 function GradientBrush($a,$z){
  [Drawing.Drawing2D.LinearGradientBrush]::new($rect,[Drawing.ColorTranslator]::FromHtml($a),[Drawing.ColorTranslator]::FromHtml($z),65.0)
 }
 $bg=GradientBrush '#203e58' '#0b102b'
 $g.FillPath($bg,$path)
 $fg=GradientBrush '#84ffe2' '#28dace'
 $side=GradientBrush '#86efff' '#8263ff'
 function Facet($brush,[int[]]$xy){
  $points=for($j=0;$j -lt $xy.Length;$j+=2){[Drawing.Point]::new($xy[$j],$xy[$j+1])}
  $g.FillPolygon($brush,[Drawing.Point[]]$points)
 }
 Facet $fg @(54,98,224,182,224,251,146,211,175,309,246,371,246,453,118,340)
 Facet $side @(458,98,288,182,288,251,366,211,337,309,266,371,266,453,394,340)
 Facet ([Drawing.Brushes]::White) @(256,51,296,106,256,158,216,106)
 Facet $fg @(201,265,256,286,311,265,256,343)
 $small=[Drawing.Bitmap]::new($b,$n,$n)
 $stream=[IO.MemoryStream]::new()
 $small.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
 $images+=,($stream.ToArray())
 foreach($item in @($small,$stream,$path,$fg,$side,$bg,$g,$b)){$item.Dispose()}
}
$writer=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\assets\RiftShelf.ico"))
try{
 $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Length)
 $offset=6+16*$sizes.Length
 for($i=0;$i -lt $sizes.Length;$i++){
  $dim=[byte]($sizes[$i]%256)
  $writer.Write([byte[]]@($dim,$dim,0,0))
  $writer.Write([uint16]1);$writer.Write([uint16]32)
  $writer.Write([int]$images[$i].Length);$writer.Write([int]$offset)
  $offset+=$images[$i].Length
 }
 foreach($png in $images){$writer.Write([byte[]]$png)}
}finally{$writer.Dispose()}

