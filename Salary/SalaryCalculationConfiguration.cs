using System.ComponentModel.DataAnnotations;

namespace SalaryWeb.Salary;

/// <summary>
/// 薪資計算配置類別
/// 對應 appsettings.json 中的 SalaryCalculation 設定
/// </summary>
public class SalaryCalculationConfiguration
{
    /// <summary>
    /// 設定區段名稱
    /// </summary>
    public const string SectionName = "SalaryCalculation";

    /// <summary>
    /// 預設公式類型
    /// </summary>
    [Required]
    public string DefaultFormulaType { get; set; } = "Standard";

    /// <summary>
    /// 公式類型對應到實際類別名稱的字典
    /// </summary>
    [Required]
    public Dictionary<string, string> FormulaTypes { get; set; } = new();
}