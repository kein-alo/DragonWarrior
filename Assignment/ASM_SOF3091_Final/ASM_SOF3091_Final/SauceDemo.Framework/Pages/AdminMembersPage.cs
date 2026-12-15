using OpenQA.Selenium;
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
        // Website hiện yêu cầu chọn giới tính. Điền các select bắt buộc còn ở giá trị rỗng,
        // giữ nguyên nhóm đã chọn ở phía trên.
        foreach (var select in Driver.FindElements(By.CssSelector("form.admin-form select[required]")))
        {
            var giaTriHienTai = select.GetAttribute("value");
            if (string.IsNullOrWhiteSpace(giaTriHienTai))
            {
                var giaTriHopLe = select.FindElements(By.TagName("option"))
                    .FirstOrDefault(option => !string.IsNullOrWhiteSpace(option.GetAttribute("value")));
                giaTriHopLe?.Click();
            }
        }
        // Gửi đúng form tạo thành viên; requestSubmit vẫn thực thi HTML validation và tránh nút bị footer che.
        var nutLuuThanhVien = WaitVisible(By.CssSelector("form.admin-form button[type='submit']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].form.requestSubmit(arguments[0]);", nutLuuThanhVien);
    }

    public bool MemberExists(string hoTen) => Driver.FindElements(By.CssSelector(".admin-table tbody tr"))
        .Any(dongThanhVien => dongThanhVien.Text.Contains(hoTen, StringComparison.OrdinalIgnoreCase));
    public bool DuaThanhVienVaoThungRac(string hoTen)
    {
        SearchMember(hoTen);
        var dong = Driver.FindElements(By.CssSelector(".admin-table tbody tr"))
            .FirstOrDefault(phanTu => phanTu.Text.Contains(hoTen, StringComparison.OrdinalIgnoreCase));
        if (dong is null) return false;
        var nutXoa = dong.FindElement(By.CssSelector("form[action*='/delete/'] button[type='submit']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", nutXoa);
        nutXoa.Click();
        var dongHo = System.Diagnostics.Stopwatch.StartNew();
        while (dongHo.Elapsed < TimeSpan.FromSeconds(Settings.TimeoutSeconds))
        {
            try { _ = Driver.SwitchTo().Alert(); break; }
            catch (NoAlertPresentException) { Thread.Sleep(100); }
        }
        Driver.SwitchTo().Alert().Accept();
        return BodyText.Contains("Đã chuyển thành viên vào thùng rác", StringComparison.OrdinalIgnoreCase);
    }
    public string BodyText => Driver.FindElement(By.TagName("body")).Text;
    public bool CreateFormVisible() => Driver.FindElements(By.Id("FullName")).Any(e => e.Displayed);
}
