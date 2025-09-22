using SalaryWeb.Salary;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// 設定薪資計算相關的 DI 服務
builder.Services.Configure<SalaryCalculationConfiguration>(
    builder.Configuration.GetSection(SalaryCalculationConfiguration.SectionName)
);

// 註冊薪資相關服務
builder.Services.AddSingleton<ISalaryFormulaFactory, SalaryFormulaFactory>();
builder.Services.AddScoped<ISalaryCalculator, SalaryCalculator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
