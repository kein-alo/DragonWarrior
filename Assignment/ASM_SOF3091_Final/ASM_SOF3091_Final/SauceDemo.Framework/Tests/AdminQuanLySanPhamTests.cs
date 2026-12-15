using ClbVo.Framework.Base;
using ClbVo.Framework.Helpers;
using ClbVo.Framework.Pages;

namespace ClbVo.Framework.Tests;

/// <summary>Kiểm thử quyền truy cập và CRUD sản phẩm của Admin theo luồng thực tế trên website.</summary>
[TestFixture]
[NonParallelizable]
public sealed class AdminQuanLySanPhamTests : BaseTest
{
    private AdminProductsPage _trangSanPham = null!;

    [SetUp]
    public void KhoiTaoTrangSanPham() => _trangSanPham = new AdminProductsPage(Driver, Settings);

    [Test]
    [Category("AdminQuanLySanPham")]
    [TestMetadata(Feature = "Quản trị sản phẩm", Steps = "Mở trực tiếp danh sách sản phẩm khi chưa đăng nhập", Expected = "Website yêu cầu đăng nhập và không hiển thị dữ liệu quản trị")]
    public void SanPham_KhachChuaDangNhap_BiChanTruyCap()
    {
        _trangSanPham.MoDanhSachTrucTiep();
        Assert.That(_trangSanPham.DuongDanHienTai, Does.Contain("/account/login").Or.Contain("/account/access-denied"));
        Assert.That(_trangSanPham.FormTaoMoiHienThi, Is.False);
    }

    [Test]
    [Category("AdminQuanLySanPham")]
    [TestMetadata(Feature = "Quản trị sản phẩm", Steps = "Đăng nhập Admin; tạo sản phẩm; xác nhận tồn kho; sửa tên và giá; xác nhận tồn kho không đổi; đưa sản phẩm vào thùng rác", Expected = "Sản phẩm được tạo và cập nhật đúng dữ liệu, tồn kho không đổi khi sửa, sau đó bị ẩn khỏi danh sách do soft delete")]
    public void Admin_SanPham_TaoSuaVaXoaMem_ThanhCong()
    {
        Assert.That(Settings.AdminEmail, Is.Not.Empty, "Cần đặt CLB_ADMIN_EMAIL cho môi trường chạy test.");
        Assert.That(Settings.AdminPassword, Is.Not.Empty, "Cần đặt CLB_ADMIN_PASSWORD cho môi trường chạy test.");
        Login.Open();
        Login.Login(Settings.AdminEmail, Settings.AdminPassword);
        var duongDanSauDangNhap = Login.CurrentPath;
        Assert.That(duongDanSauDangNhap, Does.Contain("/admin"), $"Tài khoản không vào được trang Admin. Trang hiện tại: {duongDanSauDangNhap}");

        var tenGoc = $"SP kiểm thử {DateTime.Now:MMddHHmmssfff}";
        var tenDaSua = tenGoc + " đã sửa";
        var daGuiYeuCauTao = false;
        var daXoaMem = false;
        try
        {
            _trangSanPham.MoDanhSachTuMenu();
            Assert.That(_trangSanPham.DuongDanHienTai, Does.Contain("/admin/products"), "Mục Sản phẩm trên menu phải mở đúng trang danh sách.");

            _trangSanPham.MoTaoMoi();
            Assert.That(_trangSanPham.FormTaoMoiHienThi, Is.True, "Admin cần nhìn thấy form tạo sản phẩm.");
            _trangSanPham.DienSanPham(tenGoc, "125000", "8", "Sản phẩm được tạo bởi kiểm thử tự động.");
            _trangSanPham.GuiBieuMau();
            daGuiYeuCauTao = true;
            Assert.That(_trangSanPham.DuongDanHienTai, Does.Contain("/admin/products"));
            Assert.That(_trangSanPham.NoiDungTrang, Does.Contain("Đã thêm sản phẩm"));

            _trangSanPham.TimSanPham(tenGoc);
            var dongSanPham = _trangSanPham.TimDongSanPham(tenGoc);
            Assert.That(dongSanPham, Is.Not.Null, "Sản phẩm mới phải xuất hiện khi tìm theo tên.");
            Assert.That(_trangSanPham.GetCellText(dongSanPham!, 4), Is.EqualTo("8"), "Tồn đầu kỳ phải là 8 như dữ liệu tạo.");
            _trangSanPham.MoSuaSanPham(dongSanPham!);
            Assert.That(_trangSanPham.DuongDanHienTai, Does.Match(@"/admin/products/edit/\d+$"));
            Assert.That(_trangSanPham.TonKhoBiKhoa(), Is.True, "Website khóa chỉnh sửa tồn kho tại form sản phẩm; tồn kho quản lý qua nghiệp vụ kho.");
            _trangSanPham.DienSanPham(tenDaSua, "150000", "8", "Thông tin đã được cập nhật bởi kiểm thử.");
            _trangSanPham.GuiBieuMau();
            Assert.That(_trangSanPham.NoiDungTrang, Does.Contain("Đã cập nhật sản phẩm"));

            _trangSanPham.TimSanPham(tenDaSua);
            var dongDaSua = _trangSanPham.TimDongSanPham(tenDaSua);
            Assert.That(dongDaSua, Is.Not.Null, "Sản phẩm sau sửa phải được tìm thấy theo tên mới.");
            Assert.That(_trangSanPham.GetCellText(dongDaSua!, 3), Does.Contain("150.000").Or.Contain("150,000"), "Giá sau sửa phải là 150.000 đồng.");
            Assert.That(_trangSanPham.GetCellText(dongDaSua!, 4), Is.EqualTo("8"), "Sửa thông tin sản phẩm không được tự ý thay đổi tồn kho.");

            _trangSanPham.DuaVaoThungRac(dongDaSua);
            daXoaMem = true;
            Assert.That(_trangSanPham.NoiDungTrang, Does.Contain("Đã chuyển sản phẩm vào thùng rác"));
            _trangSanPham.TimSanPham(tenDaSua);
            Assert.That(_trangSanPham.TimDongSanPham(tenDaSua), Is.Null, "Sản phẩm soft delete không còn trong danh sách bán.");
        }
        finally
        {
            // Nếu ca lỗi giữa chừng sau khi tạo, thử chuyển dữ liệu kiểm thử vào thùng rác để tránh rác trong cửa hàng.
            if (daGuiYeuCauTao && !daXoaMem)
            {
                try
                {
                    _trangSanPham.TimSanPham(tenGoc);
                    var dongConLai = _trangSanPham.TimDongSanPham(tenGoc);
                    if (dongConLai is null)
                    {
                        _trangSanPham.TimSanPham(tenDaSua);
                        dongConLai = _trangSanPham.TimDongSanPham(tenDaSua);
                    }
                    if (dongConLai is not null) _trangSanPham.DuaVaoThungRac(dongConLai);
                }
                catch (Exception loiDonDep) { TestContext.Progress.WriteLine($"Không thể dọn sản phẩm test khỏi danh sách: {loiDonDep.Message}"); }
            }
        }
    }

    [Test]
    [Category("AdminQuanLySanPham")]
    [TestMetadata(Feature = "Quản trị sản phẩm", Steps = "Đăng nhập Admin; mở form tạo; bỏ trống tên và chọn giá âm; gửi form", Expected = "HTML validation chặn gửi khi tên bắt buộc còn trống và giá nhỏ hơn 0")]
    public void Admin_SanPham_DuLieuBatHopLe_BiChanTaiForm()
    {
        Assert.That(Settings.AdminEmail, Is.Not.Empty, "Cần đặt CLB_ADMIN_EMAIL cho môi trường chạy test.");
        Assert.That(Settings.AdminPassword, Is.Not.Empty, "Cần đặt CLB_ADMIN_PASSWORD cho môi trường chạy test.");
        Login.Open();
        Login.Login(Settings.AdminEmail, Settings.AdminPassword);
        Assert.That(Login.CurrentPath, Does.Contain("/admin"));
        _trangSanPham.MoDanhSachTuMenu();
        Assert.That(_trangSanPham.DuongDanHienTai, Does.Contain("/admin/products"));
        _trangSanPham.MoTaoMoi();
        _trangSanPham.SetValueChoCaDuLieu("Price", "-1");
        Assert.That(_trangSanPham.TruongHopLe("Name"), Is.False, "Tên sản phẩm là trường bắt buộc.");
        Assert.That(_trangSanPham.TruongHopLe("Price"), Is.False, "Giá không được âm.");
        _trangSanPham.GuiBieuMau();
        Assert.That(_trangSanPham.DuongDanHienTai, Does.Contain("/admin/products/create"), "Biểu mẫu dữ liệu sai không được gửi lên server.");
    }
}
