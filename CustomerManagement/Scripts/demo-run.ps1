# 演示脚本 1：启动系统（dotnet run 会自动打开浏览器到 Swagger）
Set-Location 'E:\豆包\CustomerManagement'
Write-Host '启动 CustomerManagement.HttpApi.Host（ABP vNext 手工搭建分层版）...' -ForegroundColor Cyan
dotnet run --project .\src\CustomerManagement.HttpApi.Host\CustomerManagement.HttpApi.Host.csproj -c Release --no-build
