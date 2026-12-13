# 演示脚本 2：逐条调用接口（增删改查 + 身份证校验）
$base = 'http://localhost:5011/api/app/customer'

Write-Host '====== 1. 新增客户 POST ======' -ForegroundColor Cyan
$c = Invoke-RestMethod -Uri $base -Method Post -ContentType 'application/json; charset=utf-8' -Body '{"name":"视频演示客户","idNumber":"11010519491231002X","phone":"13812345678","remark":"录屏演示"}'
$c | ConvertTo-Json
Start-Sleep -Seconds 3

Write-Host '====== 2. 分页列表+关键字过滤 GET ======' -ForegroundColor Cyan
Invoke-RestMethod -Uri "$base`?MaxResultCount=10&Filter=演示" | ConvertTo-Json
Start-Sleep -Seconds 3

Write-Host '====== 3. 修改客户 PUT ======' -ForegroundColor Cyan
Invoke-RestMethod -Uri "$base/$($c.id)" -Method Put -ContentType 'application/json; charset=utf-8' -Body '{"name":"视频演示客户-已回访","idNumber":"11010519491231002X","phone":"13812345678","remark":"已回访"}' | ConvertTo-Json
Start-Sleep -Seconds 3

Write-Host '====== 4. 错误身份证被拦截 POST（应返回 403） ======' -ForegroundColor Cyan
try {
    Invoke-RestMethod -Uri $base -Method Post -ContentType 'application/json' -Body '{"name":"非法客户","idNumber":"123456789012345678","phone":"","remark":""}'
} catch {
    Write-Host "返回 $($_.Exception.Response.StatusCode.value__) ：$($_.ErrorDetails.Message)" -ForegroundColor Red
}
Start-Sleep -Seconds 3

Write-Host '====== 5. 删除客户 DELETE ======' -ForegroundColor Cyan
Invoke-RestMethod -Uri "$base/$($c.id)" -Method Delete
Write-Host '删除成功（204）' -ForegroundColor Green
Write-Host ''
Write-Host '全部演示完成！' -ForegroundColor Green
Start-Sleep -Seconds 8
