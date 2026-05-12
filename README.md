# LAN Chat - Logical Rooms & SQLite 

## Giới thiệu (Introduction)
Dự án LAN Chat là một hệ thống nhắn tin đa nền tảng cục bộ (Local Area Network) sử dụng kiến trúc Client-Server. Hệ thống cung cấp trải nghiệm chat tương tự các ứng dụng phổ biến như Messenger/Zalo với khả năng tạo/vào phòng chat, gửi tin nhắn, mã hóa dữ liệu, gửi file/hình ảnh, và quản lý lịch sử chat.

## Công nghệ sử dụng (Technologies)
- **Ngôn ngữ:** C# (.NET Framework 4.7.2)
- **Giao diện:** Windows Forms (WinForms)
- **Mạng (Networking):** System.Net.Sockets (TCP/IP), Kiến trúc Single-Port Multiplexing.
- **Cơ sở dữ liệu:** SQLite (Lưu trữ lịch sử chat và danh sách phòng bền vững).
- **Bảo mật:** Mã hóa đối xứng AES-256 (Advanced Encryption Standard).
- **Cấu trúc Dữ liệu:** JSON Serialization (Đóng gói Packet).
- **Xử lý File/Image:** Base64 Encoding & RTF (Rich Text Format) Injection.

## Kiến trúc Hệ thống (System Architecture)
Hệ thống sử dụng kiến trúc mạng **Single-Port Multiplexing** kết hợp **Logical Rooms (Phòng Ảo)**:
- **1 Port Duy Nhất:** Server chỉ mở một cổng mạng duy nhất (Ví dụ: 8888) để nhận mọi kết nối. Giải pháp này tiết kiệm tối đa RAM/CPU và thân thiện với Tường lửa (Firewall) so với việc mở mỗi phòng một Port.
- **Logical Rooms:** Server sử dụng `Dictionary<string, Room>` để tự động định tuyến (routing) các luồng tin nhắn ảo tới đúng các Client đang tham gia thay vì tạo các server vật lý lẻ tẻ.

---

## Các Use Cases & Workflows

### 1. Usecase: Khởi động và Quản lý Server (Dành cho Server Admin)
**Mục đích:** Admin khởi tạo mạng lưới và quản lý các luồng dữ liệu.
**Workflow:**
1. Admin mở ứng dụng Server, nhập Port (mặc định 8888) và bấm `Start Server`.
2. Server tạo một luồng `TcpListener` trên Port đó, đồng thời truy xuất vào SQLite Database để tải lại toàn bộ các phòng đã lưu trữ từ phiên trước.
3. Giao diện GUI của Server liên tục lắng nghe và cập nhật danh sách "Online Users" và "Active Rooms" mỗi 2 giây. Toàn bộ nhật ký hệ thống (Logs) được chặn bắt và in thẳng lên RichTextBox thay vì Console.
4. Admin có quyền chọn một phòng trên danh sách và bấm `Force Delete Selected Room`. Khi đó, Server sẽ kích (Kick) toàn bộ người chơi ra sảnh, xóa đối tượng phòng khỏi bộ nhớ RAM, đồng thời xóa triệt để phòng đó khỏi Database.

### 2. Usecase: Đăng nhập và Kết nối (Client)
**Mục đích:** User kết nối an toàn vào mạng lưới LAN Chat.
**Workflow:**
1. User mở ứng dụng Client, nhập thông tin IP, Port của Server và Tên hiển thị (Username).
2. Khi bấm `Connect`, Client gửi một yêu cầu TCP tới Server.
3. Nếu Username chưa bị trùng với bất kỳ ai đang online, Server chấp nhận kết nối và thêm User vào danh sách quản lý chung (Global Clients).
4. Giao diện Client mở khóa các ô nhập liệu cho chức năng phòng, thông báo `[System]: Connected to Server!`.

### 3. Usecase: Tạo và Tham gia Phòng Chat (Logical Room)
**Mục đích:** User tự tạo không gian trò chuyện riêng hoặc tham gia vào phòng có sẵn.
**Workflow:**
- **Tạo phòng:** User nhập tên phòng, mật khẩu (tùy chọn) và giới hạn người (Max Users >= 2, Client UI ngăn chặn số liệu < 2). Client gửi gói tin `CreateRoom` tới Server. Server kiểm tra trùng tên và xác minh bảo mật (số lượng >= 2). Nếu hợp lệ, Server tạo Object `Room`, lưu vào Database và phản hồi thành công.
- **Tham gia phòng:** User nhập tên phòng và mật khẩu. Client gửi gói tin `JoinRoom`. Server kiểm tra tính đúng đắn của mật khẩu và sức chứa (Max Users). Nếu hợp lệ, Server chuyển User vào luồng dữ liệu của phòng đó, đồng thời truy xuất SQLite để gửi trả lại toàn bộ tin nhắn cũ (History) giúp User đọc lại ngữ cảnh.

### 4. Usecase: Nhắn tin và Emoji (Bảo mật AES)
**Mục đích:** Giao tiếp thời gian thực, hiển thị văn bản, Emoji với định dạng giống Messenger/Zalo.
**Workflow:**
1. User gõ tin nhắn (hoặc chọn Emoji từ DropDown Menu) và nhấn `Send`.
2. Dữ liệu văn bản được mã hóa bằng thuật toán **AES-256** tại Client và bọc vào gói tin `PublicMessage`. Dữ liệu sẽ hoàn toàn vô nghĩa với bất kỳ Hacker nào bắt trộm (Sniff) được gói tin trên mạng LAN.
3. Server nhận gói tin, giải mã AES, lưu trữ tin nhắn vào SQLite (để phục vụ tính năng Lịch sử), sau đó mã hóa lại và phát (Broadcast) tới toàn bộ các Client đang có mặt trong phòng.
4. Các Client khác nhận, giải mã. Khung Chat kích hoạt thuật toán nhận diện: Tự động căn lề phải (Right-align) cho tin nhắn của chính mình, lề trái (Left) cho người khác, và ra giữa (Center) cho thông báo Hệ thống.

### 5. Usecase: Gửi Hình ảnh và File đính kèm
**Mục đích:** Truyền tải tệp tin dung lượng lớn (< 5MB) và xem trước ảnh ngay trong khung chat.
**Workflow:**
1. User bấm nút đính kèm (📎) và chọn File/Hình ảnh qua hộp thoại `OpenFileDialog`.
2. Dữ liệu File được Client đọc ra byte, mã hóa toàn bộ thành chuỗi `Base64` và đóng gói với tiền tố đặc biệt `[FILE:Tên_file:Chuỗi_Base64]`. Gói tin này sau đó cũng bị mã hóa bằng AES-256 trước khi qua Server.
3. Khi Client khác nhận và giải mã ra được tiền tố `[FILE:]`:
   - **Nếu là Hình ảnh (`.jpg, .png...`):** Client tự động giải mã Base64 ngược thành luồng `Image`. Dùng kỹ thuật Bypass ReadOnly để dán (Paste) hình ảnh trực tiếp vào khung RichTextBox, tạo trải nghiệm xem hình ảnh trực quan tuyệt đối.
   - **Nếu là File thông thường (`.docx, .pdf...`):** Client giải mã và lưu ngầm file vào thư mục `TempFiles`. Đồng thời dùng mã định dạng RTF (Rich Text Format) để in ra một nút bấm giả lập màu xanh tên là **[SAVE]**. Khi User click vào nút này, một cửa sổ `SaveFileDialog` sẽ hiện ra để chọn vị trí lưu File như một phần mềm download thực thụ.

### 6. Usecase: Ngắt Kết Nối (Disconnect)
**Mục đích:** Xử lý luồng thoát an toàn, dọn dẹp tài nguyên và bảo vệ quyền riêng tư.
**Workflow:**
1. User bấm `Disconnect` hoặc đóng cửa sổ (Sự kiện `FormClosing`).
2. Khung chat Client tự động xóa sạch (Clear) toàn bộ nội dung hiển thị để ngăn rò rỉ quyền riêng tư nếu ai đó dùng máy sau đó. Giao diện trở về trạng thái vô hiệu hóa.
3. Server bắt được tín hiệu ngắt kết nối `TcpClient`, xóa User khỏi danh sách Global. Nếu User đang trong phòng, Server sẽ xóa tên User khỏi phòng và Broadcast thông báo `[System]: <User> left the room` vào chính giữa màn hình chat của các thành viên còn lại.

---
*README này bao phủ toàn bộ vòng đời ứng dụng của dự án LAN Chat, phục vụ cho việc bảo vệ đồ án chuyên ngành Lập Trình Mạng.*
