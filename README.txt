1. Bạn tổ chức code theo cách nào? Vì sao chọn cách tổ chức đó?
Dự án tổ chức code theo kiến trúc Manager -> Init/Entity -> Data-Driven với GameManager đóng vai trò Singleton trung tâm, nắm giữ toàn bộ state toàn cục và điều phối các hệ thống với nhau. Đối tượng trong game được tách thành hai lớp: Hole và Player để dễ xử lý. ScriptableObject để tái sử dụng qua nhiều nơi. LevelData là static class để lưu tiến trình đơn giản.Các level được thiết kế dưới dạng prefab và load động từ thư mục Resources theo index, giúp thêm level mới mà không cần động đến code.
2. Nếu cần làm 100 level, bạn sẽ mở rộng hệ thống hiện tại như thế nào?
Nếu cần làm 100 level, mình sẽ tạo 1 Window Editor để SetUp level theo dạng grid cho phần Player, lưu thành json hoặc csv để load động mà không cần phải điều chỉnh prefab quá nhiều
3. Nếu dữ liệu cho thấy người chơi fail quá nhiều, bạn sẽ điều chỉnh gameplay ở đâu trước?
- Đầu tiên tăng thời gian chơi hoặc Capacity. Nhanh và không ảnh hưởng đến level khác
- Nếu vẫn không được sẽ tiến đến điều chỉnh lại số lượng player hoặc hố, tăng tốc độ di chuyển của player 
4. Theo bạn, mechanic nào trong prototype này ảnh hưởng retention nhiều nhất? Vì sao?
Mình nghĩ là cơ chế hàng đợi của Hole,việc chỉ hiện 2 hố nó tạo vòng lặp ngắn liên tục giúp người chơi luôn có mục tiêu rõ ràng và có thể nhận biết đúng màu cần để chọn player tương ứng.