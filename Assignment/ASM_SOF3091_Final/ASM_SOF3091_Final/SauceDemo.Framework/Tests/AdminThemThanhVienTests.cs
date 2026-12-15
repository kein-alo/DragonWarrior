using ClbVo.Framework.Base;
using ClbVo.Framework.Pages;
using ClbVo.Framework.Helpers;

namespace ClbVo.Framework.Tests;

/// <summary>Kiểm tra quyền truy cập khu vực quản trị và thao tác thêm thành viên.</summary>
[TestFixture]
[NonParallelizable]
public class AdminThemThanhVienTests : BaseTest
{
    private AdminMembersPage _members = null!;

    [SetUp]
    public void SetUpMembersPage() => _members = new AdminMembersPage(Driver, Settings);

    [Test]
    [Category("AdminThemThanhVien")]
    [TestMetadata(Feature = "Quản trị thành viên", Steps = "Đăng nhập Admin; mở tạo thành viên; nhập họ tên, nhóm, vai trò và chọn giới tính bắt buộc; lưu", Expected = "Thành viên mới được lưu và xuất hiện trong danh sách")]
    public void Admin_ThemThanhVienHopLe_ThanhVienHienTrongDanhSach()
    {
        Assert.That(Settings.AdminEmail, Is.Not.Empty, "Thiếu CLB_ADMIN_EMAIL.");
        Assert.That(Settings.AdminPassword, Is.Not.Empty, "Thiếu CLB_ADMIN_PASSWORD.");
        Login.Open();
        Login.Login(Settings.AdminEmail, Settings.AdminPassword);
        Assert.That(Login.CurrentPath, Does.Contain("/admin"));
        _members.OpenCreate();
        Assert.That(_members.CreateFormVisible(), Is.True);
        var hoTenThanhVienMoi = $"TV kiểm thử {DateTime.Now:MMddHHmmssfff}";
        try
        {
            _members.CreateMember(hoTenThanhVienMoi, "", "Boxing", "Võ sinh kiểm thử");
            Assert.That(_members.BodyText, Does.Contain("Đã thêm thành viên"), $"Lưu thành viên không thành công. URL={Driver.Url}; nội dung trang: {_members.BodyText}");
            _members.SearchMember(hoTenThanhVienMoi);
            Assert.That(_members.BodyText, Does.Contain(hoTenThanhVienMoi), $"Không tìm thấy thành viên qua bộ lọc tên. URL={Driver.Url}; nội dung trang: {_members.BodyText}");
        }
        finally
        {
            // Dọn đúng duy nhất bản ghi vừa tạo để lượt chạy sau không làm bẩn danh sách Admin.
            try { _members.DuaThanhVienVaoThungRac(hoTenThanhVienMoi); }
            catch (Exception loiDonDep) { TestContext.Progress.WriteLine($"Không dọn được thành viên thử: {loiDonDep.Message}"); }
        }
    }

    [Test]
    [Category("AdminThemThanhVien")]
    [TestMetadata(Feature = "Phân quyền quản trị", Steps = "Không đăng nhập; mở trực tiếp trang tạo thành viên", Expected = "Được chuyển sang đăng nhập hoặc trang từ chối truy cập")]
    public void Admin_ChuaDangNhap_KhongMoDuocTrangTaoThanhVien()
    {
        _members.OpenCreate();
        Assert.That(_members.CreateFormVisible(), Is.False);
        Assert.That(Driver.Url, Does.Contain("/account/login").Or.Contain("/account/access-denied"));
    }

    [Test]
    [Category("AdminThemThanhVien")]
    [TestMetadata(Feature = "Phân quyền quản trị", Steps = "Đăng nhập bằng tài khoản Member; mở trực tiếp trang tạo thành viên", Expected = "Tài khoản Member không được phép truy cập trang quản trị")]
    public void Admin_TaiKhoanMember_KhongMoDuocTrangQuanLyThanhVien()
    {
        Assert.That(Settings.MemberEmail, Is.Not.Empty, "Thiếu CLB_MEMBER_EMAIL.");
        Assert.That(Settings.MemberPassword, Is.Not.Empty, "Thiếu CLB_MEMBER_PASSWORD.");
        Login.Open();
        Login.Login(Settings.MemberEmail, Settings.MemberPassword);
        _members.OpenCreate();
        Assert.That(_members.CreateFormVisible(), Is.False);
        Assert.That(Driver.Url, Does.Contain("/account/access-denied").Or.Contain("/account/login"));
    }
}
