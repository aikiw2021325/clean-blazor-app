# hanbai DB と各スキーマ・テーブルを作成(接続文字列は appsettings から取得)

dotnet ef database update --project src/Modules/Product/Product.Infrastructure --startup-project src/Web --context ProductDbContext
dotnet ef database update --project src/Modules/Customer/Customer.Infrastructure --startup-project src/Web --context CustomerDbContext
dotnet ef database update --project src/Modules/Sales/Sales.Infrastructure --startup-project src/Web --context SalesDbContext

# 起動

dotnet run --project src/Web
