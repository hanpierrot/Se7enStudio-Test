## Đã thực hiện
☑ Tạo map gồm 2 phòng `1.fbx` và `2.fbx` kết nối với nhau  
☑ Char9 di chuyển tự do trong map bằng W A S D  
☑ Nhảy bằng phím Space  
☑ Xuất phát từ tủ đồ phòng 1, vượt map đến cuối ống thông gió phòng 2  
☑ Animation Run, Idle, Jump, Interact, Death theo hành động  
☑ Camera follow nhân vật theo góc nhìn thứ 3  
☑ Giữ và di chuyển chuột trái để xoay camera  
☑ Đứng cạnh cửa, nút bấm thì hiện icon tương tác  
☑ Bấm chuột trái vào icon để tương tác  
☑ Cửa ở ống thông gió ban đầu đóng  
☑ Đến sát cửa để tương tác mở cửa  
☑ Phòng 2 có các bậc platform thu gọn  
☑ Đến sát nút bấm để mở các bậc platform  
☑ Vượt qua phòng 2 bằng các platform đã mở  
☑ Death khi chạm bẫy hoặc rơi xuống vực ở phòng 2  
☑ Nút Reset load lại scene  

## Mở rộng
**Gameplay**
- Thanh gỗ rung báo trước rồi đổ khi đến gần.
- Thanh ngang rung rồi rụng khi đạp lên.
- Vẫn nhảy được ngay sau khi rời mép (coyote time).
- Đồng hồ tính giờ, lưu thời gian tốt nhất.

**Hình ảnh và giao diện**
- Bảng Game Over / Victory, hiện thời gian và kỷ lục mới.
- Nút Restart trên bảng kết quả, nút Quit.
- Fade màn hình khi vào game và chơi lại.
- Rung camera khi gỗ đổ, thanh rụng.
- Camera tự kéo gần khi bị tường che.

**Kỹ thuật**
- Gom chỉ số cân chỉnh vào `GameConfig` (ScriptableObject).
