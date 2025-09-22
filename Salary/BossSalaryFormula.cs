using System;

namespace SalaryWeb.Salary;

/// <summary>
/// 老闆薪資計算公式
/// 薪資 = 工時 * 時薪 (請假時不扣薪資)
/// </summary>
public class BossSalaryFormula : ISalaryFormula
{
    /// <summary>
    /// 取得公式名稱
    /// </summary>
    public string FormulaName => "老闆薪資計算公式 (請假不扣薪)";

    /// <summary>
    /// 計算薪資
    /// 薪資 = 工時 * 時薪 (請假時不扣薪資)
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數 (此公式中會被忽略)</param>
    /// <returns>計算後的薪資</returns>
    public float Calculate(float workHours, int hourlyWage, int privateDayOffHours)
    {
        // 老闆薪資計算：請假時不扣薪資，所以忽略 privateDayOffHours 參數
        return workHours * hourlyWage;
    }
}
