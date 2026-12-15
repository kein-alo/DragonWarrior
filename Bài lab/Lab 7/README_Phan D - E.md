# KẾT LUẬN PHẦN D VÀ E

### Phần D – Chẩn đoán và sửa lỗi bằng AI

Thông qua quá trình kiểm thử, em đã thực hiện tạo lỗi có chủ đích trong câu lệnh Assert để quan sát kết quả khi test thất bại. Sau đó, em tự phân tích nguyên nhân và sử dụng AI để hỗ trợ chẩn đoán.

AI đã xác định được lỗi do giá trị Expected không phù hợp với kết quả thực tế và đề xuất sửa từ 2 thành 1.

Qua bài thực hành, em hiểu rõ hơn cách đọc kết quả kiểm thử, xác định vị trí gây lỗi và sử dụng AI để hỗ trợ quá trình debug.

### Phần E – Đánh giá câu trả lời của AI

Em nhận thấy AI có thể hỗ trợ viết code và giải thích lỗi nhanh chóng, tuy nhiên không phải lúc nào đề xuất cũng phù hợp với source code hiện tại.

Qua ví dụ phương thức `AddToCartByName()`, em nhận thấy AI có thể sử dụng tên phương thức chưa được xác minh trong project. Nếu áp dụng trực tiếp khi phương thức chưa tồn tại, chương trình có thể gặp lỗi biên dịch.

Vì vậy, em rút ra rằng cần kiểm tra lại code do AI tạo ra, đối chiếu với source code thực tế và chạy thử trước khi sử dụng.

### Kết luận chung

Qua Phần D và E, em đã biết cách kết hợp khả năng phân tích của bản thân với công cụ AI trong quá trình kiểm thử phần mềm. AI là công cụ hỗ trợ hữu ích nhưng không thể thay thế hoàn toàn việc kiểm tra, đánh giá và xác nhận kết quả của lập trình viên.