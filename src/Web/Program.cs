using Customer.Infrastructure;
using Product.Infrastructure;
using Sales.Infrastructure;
using Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// フォームの宣言的バリデーション(ソース生成)
builder.Services.AddValidation();

// 各モジュールの登録(同一 hanbai DB をスキーマで分離)
var connectionString = builder.Configuration.GetConnectionString("hanbai")
    ?? throw new InvalidOperationException("接続文字列 'hanbai' が設定されていません。");
builder.Services.AddProductModule(connectionString);
builder.Services.AddCustomerModule(connectionString);
builder.Services.AddSalesModule(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
