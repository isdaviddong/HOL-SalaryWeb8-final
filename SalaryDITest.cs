using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SalaryWeb.Salary;

namespace SalaryWeb.Tests;

/// <summary>
/// 薪資計算 DI 功能測試程式
/// </summary>
public class SalaryCalculationDITest
{
    /// <summary>
    /// 測試 DI 容器的設定和功能
    /// </summary>
    public static void TestDIConfiguration()
    {
        // 建立模擬的配置
        var configurationData = new Dictionary<string, string>
        {
            ["SalaryCalculation:DefaultFormulaType"] = "Standard",
            ["SalaryCalculation:FormulaTypes:Standard"] = "SalaryWeb.Salary.StandardSalaryFormula",
            ["SalaryCalculation:FormulaTypes:Boss"] = "SalaryWeb.Salary.BossSalaryFormula"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationData!)
            .Build();

        // 建立服務容器
        var services = new ServiceCollection();
        
        // 註冊配置
        services.Configure<SalaryCalculationConfiguration>(
            configuration.GetSection(SalaryCalculationConfiguration.SectionName)
        );
        
        // 註冊薪資相關服務
        services.AddSingleton<ISalaryFormulaFactory, SalaryFormulaFactory>();
        services.AddScoped<ISalaryCalculator, SalaryCalculator>();

        // 建立服務提供者
        using var serviceProvider = services.BuildServiceProvider();

        // 測試服務解析
        var salaryCalculator = serviceProvider.GetRequiredService<ISalaryCalculator>();
        
        Console.WriteLine("=== 薪資計算 DI 功能測試 ===");
        Console.WriteLine();

        // 測試標準薪資計算
        var standardSalary = salaryCalculator.CalculateWithFormulaType("Standard", 160, 200, 8);
        var standardFormulaName = salaryCalculator.GetFormulaName("Standard");
        Console.WriteLine($"標準薪資計算: {standardSalary}");
        Console.WriteLine($"使用公式: {standardFormulaName}");
        Console.WriteLine();

        // 測試老闆薪資計算
        var bossSalary = salaryCalculator.CalculateWithFormulaType("Boss", 160, 200, 8);
        var bossFormulaName = salaryCalculator.GetFormulaName("Boss");
        Console.WriteLine($"老闆薪資計算: {bossSalary}");
        Console.WriteLine($"使用公式: {bossFormulaName}");
        Console.WriteLine();

        // 列出所有可用的公式類型
        var availableTypes = salaryCalculator.GetAvailableFormulaTypes();
        Console.WriteLine("可用的公式類型:");
        foreach (var type in availableTypes)
        {
            Console.WriteLine($"- {type}");
        }
        Console.WriteLine();

        // 驗證計算結果
        var expectedStandard = 160 * 200 - 8 * 200; // 30400
        var expectedBoss = 160 * 200; // 32000
        
        Console.WriteLine("=== 驗證結果 ===");
        Console.WriteLine($"標準薪資計算結果正確: {standardSalary == expectedStandard} (期望: {expectedStandard}, 實際: {standardSalary})");
        Console.WriteLine($"老闆薪資計算結果正確: {bossSalary == expectedBoss} (期望: {expectedBoss}, 實際: {bossSalary})");
        
        Console.WriteLine();
        Console.WriteLine("=== 測試完成 ===");
    }
}

/// <summary>
/// 程式入口點
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            SalaryCalculationDITest.TestDIConfiguration();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"測試過程中發生錯誤: {ex.Message}");
            Console.WriteLine($"詳細資訊: {ex}");
        }
    }
}