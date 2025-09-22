using System;

namespace SalaryWeb.Salary;

/// <summary>
/// 標準薪資計算公式
/// 薪資 = 工時 * 時薪 - (事假時數 * 時薪)
/// </summary>
public class StandardSalaryFormula : ISalaryFormula
{
    /// <summary>
    /// 取得公式名稱
    /// </summary>
    public string FormulaName => "標準薪資計算公式";

    /// <summary>
    /// 計算薪資
    /// 薪資 = 工時 * 時薪 - (事假時數 * 時薪)
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    public float Calculate(float workHours, int hourlyWage, int privateDayOffHours)
    {
        return workHours * hourlyWage - (privateDayOffHours * hourlyWage);
    }
}

