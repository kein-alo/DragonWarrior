using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Pages;

/// <summary>Page Object trang danh sách và biểu mẫu tạo thành viên trong khu vực Admin.</summary>
public class AdminMembersPage : BasePage
{
    public AdminMembersPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }
    public void OpenList() => Driver.Navigate().GoToUrl(BuildUrl("/admin/members"));
    public void SearchMember(string hoTen) => Driver.Navigate().GoToUrl(BuildUrl("/admin/members?keyword=" + Uri.EscapeDataString(hoTen)));
    public void OpenCreate() => Driver.Navigate().GoToUrl(BuildUrl("/admin/members/create"));

    public void CreateMember(string hoTen, string email, string nhom, string vaiTro, bool coTaoTaiKhoan = false)
    {
        SetValue(By.Id("FullName"), hoTen);
        if (coTaoTaiKhoan) SetValue(By.Id("email"), email);
        var oChonNhom = WaitVisible(By.Id("Category"));
        oChonNhom.Click();
        oChonNhom.FindElement(By.CssSelector($"option[value='{nhom}']")).Click();
        SetValue(By.Id("Role"), vaiTro);
        // Gửi đúng form tạo thành viên; requestSubmit vẫn thực thi HTML validation và tránh nút bị footer che.
        var nutLuuThanhVien = WaitVisible(By.CssSelector("form.admin-form button[type='submit']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].form.requestSubmit(arguments[0]);", nutLuuThanhVien);
    }

    public bool MemberExists(string hoTen) => Driver.FindElements(By.CssSelector(".admin-table tbody tr"))
        .Any(dongThanhVien => dongThanhVien.Text.Contains(hoTen, StringComparison.OrdinalIgnoreCase));
    public string BodyText => Driver.FindElement(By.TagName("body")).Text;
    public bool CreateFormVisible() => Driver.FindElements(By.Id("FullName")).Any(e => e.Displayed);
}
