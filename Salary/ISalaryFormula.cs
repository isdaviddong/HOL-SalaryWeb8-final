using System;

namespace SalaryWeb.Salary;

/// <summary>
/// 薪資計算公式介面
/// 定義薪資計算的合約
/// </summary>
public interface ISalaryFormula
{
    /// <summary>
    /// 計算薪資
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    float Calculate(float workHours, int hourlyWage, int privateDayOffHours);

    /// <summary>
    /// 取得公式名稱
    /// </summary>
    string FormulaName { get; }
}
