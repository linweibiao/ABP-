# 生成三种格式的导入测试样例文件（零依赖，直接写 OpenXML 的 zip 包）
$ErrorActionPreference = 'Stop'
$dir = 'E:\豆包\导入样例'
New-Item -ItemType Directory -Force -Path $dir | Out-Null
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Write-ZipEntry($zip, [string]$name, [string]$content) {
    $entry = $zip.CreateEntry($name)
    $sw = New-Object System.IO.StreamWriter($entry.Open(), (New-Object System.Text.UTF8Encoding($false)))
    $sw.Write($content)
    $sw.Close()
}

# ---------- 1. Excel (.xlsx，单元格用 inlineStr，不需要 sharedStrings) ----------
$rows = @(
    @('客户姓名', '身份证号码'),
    @('张三', '11010519491231002X'),
    @('李四', '110105195001010012'),
    @('王五', '123456789012345678'),
    @('赵六', '110105197001011233')
)
$sheetRows = ''
$r = 0
foreach ($row in $rows) {
    $r++
    $cells = ''
    $c = 0
    foreach ($cell in $row) {
        $c++
        $ref = [char](64 + $c) + $r
        $cells += "<c r=`"$ref`" t=`"inlineStr`"><is><t>$cell</t></is></c>"
    }
    $sheetRows += "<row r=`"$r`">$cells</row>"
}

$contentTypes = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>'
$rels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>'
$workbook = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="客户" sheetId="1" r:id="rId1"/></sheets></workbook>'
$wbRels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>'
$sheet1 = "<?xml version=`"1.0`" encoding=`"UTF-8`" standalone=`"yes`"?><worksheet xmlns=`"http://schemas.openxmlformats.org/spreadsheetml/2006/main`"><sheetData>$sheetRows</sheetData></worksheet>"

$xlsxPath = Join-Path $dir '客户名单样例.xlsx'
if (Test-Path $xlsxPath) { Remove-Item $xlsxPath }
$fs = [System.IO.File]::Open($xlsxPath, [System.IO.FileMode]::CreateNew)
$zip = New-Object System.IO.Compression.ZipArchive($fs, [System.IO.Compression.ZipArchiveMode]::Create)
Write-ZipEntry $zip '[Content_Types].xml' $contentTypes
Write-ZipEntry $zip '_rels/.rels' $rels
Write-ZipEntry $zip 'xl/workbook.xml' $workbook
Write-ZipEntry $zip 'xl/_rels/workbook.xml.rels' $wbRels
Write-ZipEntry $zip 'xl/worksheets/sheet1.xml' $sheet1
$zip.Dispose()
$fs.Close()
"已生成: $xlsxPath"

# ---------- 2. Word (.docx，正文放一个表格) ----------
$docRows = ''
foreach ($row in $rows) {
    $cells = ''
    foreach ($cell in $row) {
        $cells += "<w:tc><w:p><w:r><w:t>$cell</w:t></w:r></w:p></w:tc>"
    }
    $docRows += "<w:tr>$cells</w:tr>"
}
$docContentTypes = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/></Types>'
$docRels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/></Relationships>'
$document = "<?xml version=`"1.0`" encoding=`"UTF-8`" standalone=`"yes`"?><w:document xmlns:w=`"http://schemas.openxmlformats.org/wordprocessingml/2006/main`"><w:body><w:tbl>$docRows</w:tbl><w:p/><w:sectPr/></w:body></w:document>"

$docxPath = Join-Path $dir '客户名单样例.docx'
if (Test-Path $docxPath) { Remove-Item $docxPath }
$fs2 = [System.IO.File]::Open($docxPath, [System.IO.FileMode]::CreateNew)
$zip2 = New-Object System.IO.Compression.ZipArchive($fs2, [System.IO.Compression.ZipArchiveMode]::Create)
Write-ZipEntry $zip2 '[Content_Types].xml' $docContentTypes
Write-ZipEntry $zip2 '_rels/.rels' $docRels
Write-ZipEntry $zip2 'word/document.xml' $document
$zip2.Dispose()
$fs2.Close()
"已生成: $docxPath"

# ---------- 3. TXT（每行：姓名 空格 身份证号） ----------
$txt = @(
    '张三 11010519491231002X',
    '李四 110105195001010012',
    '王五 123456789012345678',
    '赵六 110105197001011233'
) -join "`r`n"
$txtPath = Join-Path $dir '客户名单样例.txt'
[System.IO.File]::WriteAllText($txtPath, $txt, (New-Object System.Text.UTF8Encoding($false)))
"已生成: $txtPath"

# ---------- 4. CSV（表头 + 数据） ----------
$csv = @(
    '客户姓名,身份证号码',
    '张三,11010519491231002X',
    '李四,110105195001010012',
    '王五,123456789012345678',
    '赵六,110105197001011233'
) -join "`r`n"
$csvPath = Join-Path $dir '客户名单样例.csv'
[System.IO.File]::WriteAllText($csvPath, $csv, (New-Object System.Text.UTF8Encoding($false)))
"已生成: $csvPath"
