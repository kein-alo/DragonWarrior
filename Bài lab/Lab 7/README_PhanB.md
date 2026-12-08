## Lab 7 - Phần B: Chọn lọc & thẩm định test case

Đối chiếu 18 test case AI đề xuất ở Phần A (chức năng Login) với hành vi thật của https://www.saucedemo.com/.

| ID | Quyết định | Hành vi thật trên trang / Lý do |
|---|---|---|
| TC01 | GIỮ | Đăng nhập thành công, vào trang Products |
| TC02 | GIỮ | `problem_user` đăng nhập được |
| TC03 | SỬA | Đăng nhập được nhưng chậm; test phải chờ có điều kiện, không dùng Thread.Sleep |
| TC04 | SỬA | Thông báo thật: `Epic sadface: Username is required`. AI ghi sai nội dung ("không được để trống"); đây là validation bắt buộc nhập, không phải ca biên |
| TC05 | SỬA | Thông báo thật: `Epic sadface: Password is required`; không phải ca biên |
| TC06 | GIỮ | Để trống cả hai ô: hiện `Epic sadface: Username is required` |
| TC07 | BỎ | Xem lý do 1 |
| TC08 | BỎ | Xem lý do 1 |
| TC09 | SỬA | Username có khoảng trắng đầu/cuối; kỳ vọng: `Username and password do not match any user in this service` |
| TC10 | GIỮ | Thông báo: `Epic sadface: Username and password do not match any user in this service` |
| TC11 | GIỮ | Cùng thông báo `do not match` |
| TC12 | GIỮ | Cùng thông báo `do not match` |
| TC13 | SỬA | Thông báo thật: `Epic sadface: Sorry, this user has been locked out.` (AI chỉ ghi chung chung) |
| TC14 | GIỮ | Ca đại diện cho nhóm ký tự đặc biệt; thông báo `do not match` |
| TC15 | BỎ | Xem lý do 2 |
| TC16 | BỎ | Xem lý do 3 |
| TC17 | SỬA | Username phân biệt chữ hoa/thường: `STANDARD_USER` không đăng nhập được, thông báo `do not match` |
| TC18 | SỬA | Hai ô chứa dấu cách là chuỗi không rỗng; kỳ vọng: `do not match`, không phải `required` |

Tổng: 6 GIỮ, 8 SỬA, 4 BỎ.

### Lý do BỎ

1. **TC07, TC08 (username/password 1 ký tự):** hệ thống không có quy tắc độ dài tối thiểu hay tối đa nên không tồn tại giá trị biên thật. Nhập `a` chỉ là sai username/password, trùng nhóm với TC10, TC11 và cho cùng một thông báo.
2. **TC15 (password chứa ký tự đặc biệt):** trang không kiểm tra ký tự đầu vào, nên đây vẫn chỉ là sai password, trùng TC11. Giữ TC14 làm ca đại diện cho nhóm ký tự đặc biệt.
3. **TC16 (SQL Injection):** đây là kiểm thử bảo mật, ngoài phạm vi kiểm thử chức năng đăng nhập; kết quả trên trang demo cũng chỉ là thông báo sai thông tin như TC10, không thêm giá trị kiểm thử.

### Phát hiện lỗi của AI

TC04 và TC05: AI bịa nội dung thông báo ("Username/Password không được để trống"). Khi thử trên trang thật, thông báo là `Username is required` và `Password is required`.