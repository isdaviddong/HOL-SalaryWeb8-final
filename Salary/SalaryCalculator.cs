using System;

namespace SalaryWeb.Salary;

/// <summary>
/// 薪資計算器介面
/// </summary>
public interface ISalaryCalculator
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
    /// 計算指定公式類型的薪資
    /// </summary>
    /// <param name="formulaType">公式類型</param>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    float CalculateWithFormulaType(string formulaType, float workHours, int hourlyWage, int privateDayOffHours);

    /// <summary>
    /// 取得指定公式類型的公式名稱
    /// </summary>
    /// <param name="formulaType">公式類型</param>
    /// <returns>公式名稱</returns>
    string GetFormulaName(string formulaType);

    /// <summary>
    /// 取得所有可用的公式類型
    /// </summary>
    /// <returns>公式類型清單</returns>
    IEnumerable<string> GetAvailableFormulaTypes();
}

/// <summary>
/// 薪資計算器
/// 使用策略模式支援不同的薪資計算公式
/// </summary>
public class SalaryCalculator : ISalaryCalculator
{
    private readonly ISalaryFormulaFactory _formulaFactory;
    private readonly ISalaryFormula _defaultFormula;

    /// <summary>
    /// 建構子，注入薪資公式工廠
    /// </summary>
    /// <param name="formulaFactory">薪資公式工廠</param>
    public SalaryCalculator(ISalaryFormulaFactory formulaFactory)
    {
        _formulaFactory = formulaFactory ?? throw new ArgumentNullException(nameof(formulaFactory));
        _defaultFormula = _formulaFactory.CreateDefaultFormula();
    }

    /// <summary>
    /// 計算薪資（使用預設公式）
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    public float Calculate(float workHours, int hourlyWage, int privateDayOffHours)
    {
        return _defaultFormula.Calculate(workHours, hourlyWage, privateDayOffHours);
    }

    /// <summary>
    /// 計算指定公式類型的薪資
    /// </summary>
    /// <param name="formulaType">公式類型</param>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    public float CalculateWithFormulaType(string formulaType, float workHours, int hourlyWage, int privateDayOffHours)
    {
        var formula = _formulaFactory.CreateFormula(formulaType);
        return formula.Calculate(workHours, hourlyWage, privateDayOffHours);
    }

    /// <summary>
    /// 取得指定公式類型的公式名稱
    /// </summary>
    /// <param name="formulaType">公式類型</param>
    /// <returns>公式名稱</returns>
    public string GetFormulaName(string formulaType)
    {
        var formula = _formulaFactory.CreateFormula(formulaType);
        return formula.FormulaName;
    }

    /// <summary>
    /// 取得所有可用的公式類型
    /// </summary>
    /// <returns>公式類型清單</returns>
    public IEnumerable<string> GetAvailableFormulaTypes()
    {
        return _formulaFactory.GetAvailableFormulaTypes();
    }

    /// <summary>
    /// 取得目前預設公式的名稱
    /// </summary>
    public string CurrentFormulaName => _defaultFormula.FormulaName;

    /// <summary>
    /// 靜態方法，使用標準公式計算薪資（向後相容）
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    public static float CalculateWithStandardFormula(
        float workHours,
        int hourlyWage,
        int privateDayOffHours
    )
    {
        var standardFormula = new StandardSalaryFormula();
        return standardFormula.Calculate(workHours, hourlyWage, privateDayOffHours);
    }
}
