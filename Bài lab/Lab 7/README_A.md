```
# 🧪 Lab 7 — Khai thác AI chuyên sâu trong quy trình kiểm thử
![C#](https://shields.io)
![Selenium](https://shields.io)
![NUnit](https://shields.io)
![Pattern](https://shields.io)
* **Repository:** Framework kiểm thử tự động SauceDemo *(kế thừa từ Bài 5)*
* **Trang kiểm thử (AUT):**
[https://www.saucedemo.com](https://www.saucedemo.com)
---
```

```
## 🧪 Thành viên và phân công công việc
| Thành viên | Phần phụ trách | Nội dung thực hiện |
| :--- | :---: | :--- |
| **Khoa** | **A** | Prompt và sinh bộ test case |
| **Bao Nam** | **B** | Chọn lọc và thẩm định test case |
| **Nguyễn Quý Kiên** | **C** | Sinh code đúng chuẩn framework |
| **Banhh** | **D, E** | Debug có AI và bắt AI sai |
> **🧪 Ghi chú:** Trong repository này, **Khoa** phụ trách Phần A và **Nguyễn Quý
Kiên** phụ trách Phần C. *(Nếu một thành viên đảm nhận cả hai phần A và C, vui
lòng cập nhật lại bảng phân công cho khớp thực tế).*
```

```
## 🧪 Cấu trúc tài liệu
```text
.
├── README.md
├── docs/
│   ├── PhanA_Prompt_TestCases.md
│   ├── PhanB_Review_TestCases.md
│   ├── PhanC_Checklist.md
│   └── PhanDE_Debug_AI.md
└── screenshots/
    ├── A_prompt.png
    ├── A_output.png
    ├── C_build.png
    ├── C_test.png
    ├── D_before.png
    ├── D_after.png
    └── E_ai_wrong.png
```
```

`## 🧪 PHẦN A — Prompt và sinh bộ test case (20%) ### A.1. Tính năng được chọn * **Phạm vi:** Thêm sản phẩm vào giỏ hàng (`Add to cart`) và kiểm tra giỏ hàng (`Cart page`) trên `saucedemo.com`. * **Lý do lựa chọn:** Tính năng có nhiều trạng thái giao diện động (cập nhật badge số lượng, chuyển đổi nút `Add` \(\leftrightarrow\) `Remove`), nhiều trường hợp biên (thêm nhiều sản phẩm, xóa lặp lại) và ca lỗi ngoại lệ (truy cập trang giỏ hàng khi chưa đăng nhập). ### A.2. Prompt nguyên văn gửi AI >` ⚠️� `**Hướng dẫn:** Dán **NGUYÊN VĂN** prompt bên dưới, giữ đủ 4 thành phần và in đậm nhãn.` 

```
* **[Vai trò]** Bạn là Senior QA Engineer chuyên viết test case cho web app e-
commerce…
```

```
* **[Ngữ cảnh framework]** Dự án dùng C# + Selenium + NUnit, theo mô hình POM
(`BaseTest`/`BasePage`). Trang test là `saucedemo.com` với các tài khoản
`standard_user`, `locked_out_user`, `problem_user`, mật khẩu `secret_sauce`…
* **[Yêu cầu]** Liệt kê test case cho tính năng Add to cart và Cart page, gồm 3
nhóm: ca thường, ca biên, ca lỗi. Mỗi ca ghi rõ ID, tên, tiền điều kiện, các
bước, dữ liệu, kết quả mong đợi. Tối thiểu 12-15 ca, phân bổ đều 3 nhóm.
* **[Định dạng đầu ra]** Trả về bảng Markdown với các cột: `ID | Loại ca | Tên
ca | Tiền điều kiện | Các bước | Dữ liệu | Kết quả mong đợi`.
```

👉 `*Xem chi tiết đầy đủ tại:* [`docs/PhanA_Prompt_TestCases.md`](docs/PhanA_Prompt_TestCases.md)` 

`### A.3. Kết quả AI trả về >` ⚠️� `**Hướng dẫn:** Dán nguyên văn bảng do AI sinh ra (**KHÔNG** chỉnh sửa) để làm bằng chứng đối chiếu.` 

```
| ID | Loại ca | Tên ca | Tiền điều kiện | Các bước | Dữ liệu | Kết quả mong đợi
|
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TC01** | Thường | Thêm 1 sản phẩm | Đã login `standard_user` | 1. Mở
inventory<br>2. Click `"Add to cart"` ở Sauce Labs Backpack | – | Badge = `1`,
nút đổi `"Remove"` |
```

```
| … | … | … | … | … | … | … |
```

```
### A.4. Ảnh chụp hội thoại
```

```
* Hình ảnh minh chứng được lưu trữ tại: `screenshots/A_prompt.png` và
`screenshots/A_output.png`.
```

`##` 💻 `PHẦN C — Sinh code đúng chuẩn framework (25%)` 

`### C.1. Prompt sinh code (nguyên văn) >` ⚠️� `**Hướng dẫn:** Dán **NGUYÊN VĂN** prompt, nêu rõ 6 quy ước và đính kèm nội dung file mẫu `BasePage.cs` / `LoginPage.cs`.` 

```
**Các quy ước bắt buộc trong prompt:**
```

`1. Kế thừa đúng lớp cơ sở `BaseTest` / `BasePage`.` 

`2. Sử dụng hàm `Tim()` có cơ chế chờ (Explicit Wait) của `BasePage`, tuyệt đối không dùng `Thread.Sleep`.` 

`3. Khai báo Locator ở phạm vi `private readonly By`.` 

`4. Tái sử dụng các Page Object đã có, không viết lại từ đầu.` 

`5. Không khởi tạo `driver` trực tiếp bên trong lớp Page hoặc Test.` 

`6. Tuân thủ chặt chẽ `namespace`, quy tắc đặt tên (naming convention) và cấu trúc thư mục của repo Bài 5.` 

```
* **Tài liệu đính kèm trong prompt:** File mẫu `BasePage.cs` và `LoginPage.cs`
để AI học theo phong cách code.
```

```
### C.2. Code AI sinh (đã thẩm định và giữ lại)
* **Phạm vi file:** `Pages/CartPage.cs` và test method
`AddToCart_ShouldIncreaseBadge()`.
```

```
### C.3. Checklist thẩm định 6 điểm
```

```
| # | Tiêu chí thẩm định | Trạng thái | Bằng chứng đối chiếu |
```

- `| :---: | :--- | :---: | :--- |` 

- `| **1** | **Locator thật** *(kiểm tra bằng DevTools `Ctrl+F` trong DOM)* | 🧪 Đạt | Ảnh chụp DOM của từng locator |` 

- `| **2** | **Assert đúng nghiệp vụ** | 🧪 Đạt | Câu lệnh Assert khớp kỳ vọng nghiệp vụ |` 

- `| **3** | **Dùng wait (`Tim()`), không `Thread.Sleep`** | 🧪 Đạt | Chạy `grep` 

```
Thread.Sleep` trả về 0 kết quả |
```

```
| **4** | **Đúng chuẩn khung** *(`BaseTest`/`BasePage`, locator `private`, không
tạo `driver`)* | 🧪 Đạt | So sánh Diff với các file mẫu |
| **5** | **Code sạch, không thừa** *(không dead code / log rác)* | 🧪 Đạt |
Review thủ công toàn bộ file |
```

- `| **6** | **Hiểu từng dòng code** *(giải thích được logic giữ lại)* | 🧪 Đạt | Ghi chú giải thích chi tiết từng dòng |` 

👉 `*Xem chi tiết đầy đủ tại:*` 

```
[`docs/PhanC_Checklist.md`](docs/PhanC_Checklist.md)
```

```
### C.4. Kết quả build và chạy test
```

```
```bash
```

```
dotnet build   # -> Build succeeded
dotnet test    # -> Passed! - Failed: 0, Passed: N
```
```

```
* Hình ảnh minh chứng kết quả chạy lệnh được lưu tại: `screenshots/C_build.png`
và `screenshots/C_test.png`.
```

```
### C.5. Quy chuẩn Commit
```

```
```text
```

```
test: them CartPage va test method add-to-cart (AI de xuat, da tham dinh)
```
```

```
## 🧪 Liên kết tài liệu các phần khác (B, D, E)
```

- `**Phần B (Bao Nam) — Chọn lọc và thẩm định test case:** Xem tại [`docs/PhanB_Review_TestCases.md`](docs/PhanB_Review_TestCases.md)` 

- `**Phần D & E (Banhh) — Debug có AI và bắt AI sai:** Xem tại [`docs/PhanDE_Debug_AI.md`](docs/PhanDE_Debug_AI.md)` 

# `##` 🛡️� `Nguyên tắc & Lưu ý chung khi dùng AI` 

```
* **Kiểm soát chất lượng:** AI chỉ đóng vai trò tạo bản nháp; mọi test case và
mã nguồn đều đã được thành viên thẩm định thủ công.
```

```
* **Bảo mật thông tin:** Đã che (mask) toàn bộ mật khẩu, token và dữ liệu nhạy
cảm trước khi cung cấp log cho AI.
```

```
* **Xác thực DOM:** Mọi locator do AI đề xuất đều được kiểm tra trực tiếp trên
DevTools của trình duyệt trước khi commit lên repository.
```

