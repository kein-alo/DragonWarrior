## Phần E — AI sinh test case & thẩm định

### 1. Ô nhập được chọn
- Ô nhập: **Username** trên màn hình đăng nhập.

### 2. Prompt đã dùng
> Đề xuất danh sách test case kiểm thử cho ô nhập Username trên màn hình đăng nhập website, bao gồm các trường hợp hợp lệ, bỏ trống, sai dữ liệu, biên độ dài, ký tự đặc biệt và bảo mật cơ bản. Trình bày dưới dạng bảng gồm: Mã TC, Mục tiêu, Dữ liệu đầu vào, Kết quả mong đợi.

### 3. Toàn bộ kết quả AI trả về

| Mã TC | Mục tiêu | Dữ liệu đầu vào | Kết quả mong đợi |
| :--- | :--- | :--- | :--- |
| TC01 | Đăng nhập với username hợp lệ | `standard_user` | Chấp nhận giá trị nhập, cho phép đăng nhập nếu mật khẩu đúng |
| TC02 | Bỏ trống ô Username | `""` (rỗng) | Báo lỗi yêu cầu nhập Username, không gửi form |
| TC03 | Nhập chỉ toàn khoảng trắng | `"     "` | Báo lỗi Username không hợp lệ hoặc yêu cầu nhập lại |
| TC04 | Username không tồn tại trong hệ thống | `user_khong_ton_tai_999` | Từ chối đăng nhập, hiển thị thông báo lỗi phù hợp |
| TC05 | Username vượt quá giới hạn độ dài tối đa (ví dụ > 255 ký tự) | Chuỗi 300 ký tự `'a'` | Chặn hoặc báo lỗi vượt quá độ dài cho phép |
| TC06 | Username chứa ký tự đặc biệt | `user!@#$%^&*()` | Xử lý an toàn, không lỗi hệ thống; báo lỗi nếu quy tắc không cho phép |
| TC07 | Thử chèn SQL Injection vào ô Username | `' OR '1'='1` | Không thực thi câu lệnh SQL trái phép, đăng nhập thất bại và báo lỗi |
| TC08 | Thử chèn mã XSS vào ô Username | `<script>alert(1)</script>` | Không thực thi mã script trên trình duyệt, escape/lọc dữ liệu an toàn |
| TC09 | Phân biệt chữ hoa và chữ thường của Username | `STANDARD_USER` | Đối chiếu đúng theo quy tắc phân biệt hoa/thường của hệ thống |
| TC10 | Kiểm tra hiệu năng tải trang khi nhập Username 10.000 lần liên tiếp | Chuỗi lặp 10.000 lần | Thời gian phản hồi dưới 200ms và không tăng bộ nhớ bất thường |

### 4. Thẩm định & các test case không phù hợp

- **TC05 (Username vượt quá giới hạn độ dài tối đa — chuỗi 300 ký tự):**
  - **Không phù hợp** vì AI tự giả định giới hạn độ dài và kỳ vọng hệ thống chặn/báo lỗi khi chưa có tài liệu SRS/yêu cầu xác nhận giới hạn này. Nhiều form đăng nhập không giới hạn cứng ở mức 255 ký tự trên giao diện mà chỉ kiểm tra tài khoản hợp lệ khi xác thực.
- **TC10 (Kiểm tra hiệu năng tải trang khi nhập Username 10.000 lần liên tiếp):**
  - **Không phù hợp** vì đây là bài toán kiểm thử hiệu năng/tải (performance/load test), không phải test case chức năng/nhập liệu cho một ô input đơn lẻ trên giao diện, đồng thời khó kiểm chứng trực tiếp bằng test giao diện thông thường.