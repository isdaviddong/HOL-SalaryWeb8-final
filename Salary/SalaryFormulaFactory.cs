using Microsoft.Extensions.Options;
using System.Reflection;

namespace SalaryWeb.Salary;

/// <summary>
/// 薪資公式工廠介面
/// </summary>
public interface ISalaryFormulaFactory
{
    /// <summary>
    /// 根據類型名稱建立薪資公式實例
    /// </summary>
    /// <param name="formulaType">公式類型</param>
    /// <returns>薪資公式實例</returns>
    ISalaryFormula CreateFormula(string formulaType);

    /// <summary>
    /// 建立預設薪資公式實例
    /// </summary>
    /// <returns>預設薪資公式實例</returns>
    ISalaryFormula CreateDefaultFormula();

    /// <summary>
    /// 取得所有可用的公式類型
    /// </summary>
    /// <returns>公式類型清單</returns>
    IEnumerable<string> GetAvailableFormulaTypes();
}

/// <summary>
/// 薪資公式工廠實作
/// </summary>
public class SalaryFormulaFactory : ISalaryFormulaFactory
{
    private readonly SalaryCalculationConfiguration _configuration;

    public SalaryFormulaFactory(IOptions<SalaryCalculationConfiguration> configuration)
    {
        _configuration = configuration.Value ?? throw new ArgumentNullException(nameof(configuration));
    }

    /// <summary>
    /// 根據類型名稱建立薪資公式實例
    /// </summary>
    /// <param name="formulaType">公式類型</param>
    /// <returns>薪資公式實例</returns>
    public ISalaryFormula CreateFormula(string formulaType)
    {
        if (string.IsNullOrWhiteSpace(formulaType))
        {
            return CreateDefaultFormula();
        }

        if (!_configuration.FormulaTypes.TryGetValue(formulaType, out var className))
        {
            throw new ArgumentException($"不支援的公式類型: {formulaType}", nameof(formulaType));
        }

        return CreateFormulaByClassName(className);
    }

    /// <summary>
    /// 建立預設薪資公式實例
    /// </summary>
    /// <returns>預設薪資公式實例</returns>
    public ISalaryFormula CreateDefaultFormula()
    {
        return CreateFormula(_configuration.DefaultFormulaType);
    }

    /// <summary>
    /// 取得所有可用的公式類型
    /// </summary>
    /// <returns>公式類型清單</returns>
    public IEnumerable<string> GetAvailableFormulaTypes()
    {
        return _configuration.FormulaTypes.Keys;
    }

    /// <summary>
    /// 根據類別名稱建立薪資公式實例
    /// </summary>
    /// <param name="className">類別名稱</param>
    /// <returns>薪資公式實例</returns>
    private ISalaryFormula CreateFormulaByClassName(string className)
    {
        var type = Type.GetType(className);
        if (type == null)
        {
            throw new InvalidOperationException($"找不到類別: {className}");
        }

        if (!typeof(ISalaryFormula).IsAssignableFrom(type))
        {
            throw new InvalidOperationException($"類別 {className} 未實作 ISalaryFormula 介面");
        }

        var instance = Activator.CreateInstance(type) as ISalaryFormula;
        return instance ?? throw new InvalidOperationException($"無法建立類別 {className} 的實例");
    }
}