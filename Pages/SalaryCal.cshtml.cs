using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SalaryWeb.Salary;
using System.ComponentModel.DataAnnotations;

namespace SalaryWeb.Pages;

/// <summary>
/// 薪資計算頁面模型
/// </summary>
public class SalaryCalModel : PageModel
{
    private const int WORK_HOURS_PER_DAY = 8;
    private readonly ISalaryCalculator _salaryCalculator;

    /// <summary>
    /// 建構子，注入薪資計算服務
    /// </summary>
    /// <param name="salaryCalculator">薪資計算服務</param>
    public SalaryCalModel(ISalaryCalculator salaryCalculator)
    {
        _salaryCalculator = salaryCalculator ?? throw new ArgumentNullException(nameof(salaryCalculator));
    }

    /// <summary>
    /// 薪資計算類型：Standard(一般員工) 或 Boss(主管)
    /// </summary>
    [BindProperty]
    public string SalaryType { get; set; } = "Standard";

    /// <summary>
    /// 時薪
    /// </summary>
    [BindProperty]
    [Required(ErrorMessage = "請輸入時薪")]
    [Range(1, int.MaxValue, ErrorMessage = "時薪必須大於0")]
    [Display(Name = "時薪")]
    public int HourlyWage { get; set; }

    /// <summary>
    /// 上班天數
    /// </summary>
    [BindProperty]
    [Required(ErrorMessage = "請輸入上班天數")]
    [Range(0, 31, ErrorMessage = "上班天數必須在0-31之間")]
    [Display(Name = "上班天數")]
    public float WorkDays { get; set; }

    /// <summary>
    /// 請假天數
    /// </summary>
    [BindProperty]
    [Range(0, 31, ErrorMessage = "請假天數必須在0-31之間")]
    [Display(Name = "請假天數")]
    public float LeaveDays { get; set; }

    /// <summary>
    /// 計算後的薪資
    /// </summary>
    public float CalculatedSalary { get; set; }

    /// <summary>
    /// 使用的計算公式名稱
    /// </summary>
    public string FormulaName { get; set; } = string.Empty;

    /// <summary>
    /// 總工作時數
    /// </summary>
    public float TotalWorkHours { get; set; }

    /// <summary>
    /// 總請假時數
    /// </summary>
    public float TotalLeaveHours { get; set; }

    /// <summary>
    /// 是否已進行計算
    /// </summary>
    public bool HasCalculated { get; set; }

    /// <summary>
    /// GET 請求處理
    /// </summary>
    public void OnGet()
    {
        // 初始化預設值
        HourlyWage = 0;
        WorkDays = 0;
        LeaveDays = 0;
        HasCalculated = false;
    }

    /// <summary>
    /// POST 請求處理 - 執行薪資計算
    /// </summary>
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            HasCalculated = false;
            return Page();
        }

        try
        {
            // 驗證業務邏輯
            if (LeaveDays > WorkDays)
            {
                ModelState.AddModelError(string.Empty, "請假天數不能超過上班天數");
                HasCalculated = false;
                return Page();
            }

            // 計算工作時數和請假時數
            TotalWorkHours = WorkDays * WORK_HOURS_PER_DAY;
            TotalLeaveHours = LeaveDays * WORK_HOURS_PER_DAY;

            // 使用注入的薪資計算服務
            CalculatedSalary = _salaryCalculator.CalculateWithFormulaType(
                SalaryType, 
                TotalWorkHours, 
                HourlyWage, 
                (int)TotalLeaveHours
            );
            FormulaName = _salaryCalculator.GetFormulaName(SalaryType);
            HasCalculated = true;

            return Page();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"計算過程發生錯誤：{ex.Message}");
            HasCalculated = false;
            return Page();
        }
    }
}