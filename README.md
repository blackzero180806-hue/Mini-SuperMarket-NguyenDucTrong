HƯỚNG DẪN ĐẨY SOLUTION LÊN GITHUB BẰNG VISUAL STUDIO

Phần 1: Thêm tệp README.md vào Solution ngay trên Visual Studio

Trước khi đẩy code lên GitHub, bạn cần tạo tệp README.md ngay tại thư mục gốc của Solution để làm trang giới thiệu cho dự án.

Mở Solution (Mini-SuperMarket-hotensinhvien) trên Visual Studio.

Nhìn sang cửa sổ Solution Explorer, nhấp chuột phải vào tên Solution (dòng trên cùng)  chọn Open Folder in File Explorer.

Tại thư mục vừa mở (cùng cấp với tệp .sln), nhấp chuột phải vào khoảng trống  chọn New  Text Document.

Đổi tên tệp thành README.md (xóa bỏ đuôi .txt, nếu Windows hỏi xác nhận đổi định dạng thì bấm Yes).

Mở tệp README.md bằng Visual Studio (hoặc Notepad), dán toàn bộ mẫu ở Phần 3 bên dưới vào, điền đầy đủ thông tin sinh viên và nhấn Ctrl + S để lưu lại.

Phần 2: Các bước đẩy Solution lên GitHub bằng giao diện Visual Studio

Visual Studio tích hợp sẵn công cụ Git, giúp bạn đẩy bài lên GitHub chỉ bằng vài cú click chuột mà không cần gõ lệnh.

Bước 1: Đăng nhập tài khoản GitHub vào Visual Studio

Trên thanh menu trên cùng của Visual Studio, chọn Git  Create Git Repository... (hoặc bấm vào nút Add to Source Control ở góc dưới cùng bên phải màn hình  chọn Git).

Cửa sổ Create a Git repository hiện ra. Ở cột bên trái, chọn mục GitHub.

Nếu chưa đăng nhập, bấm vào Account  Add an account...  GitHub. Trình duyệt web sẽ mở ra để bạn đăng nhập và bấm Authorize cấp quyền cho Visual Studio.

Bước 2: Cấu hình và đẩy dự án lên GitHub (Lần đầu)

Tại cửa sổ Create a Git repository:

Local path: Giữ nguyên đường dẫn thư mục chứa Solution của bạn.

Git ignore template: Đảm bảo đang chọn mặc định là VisualStudio (Visual Studio sẽ tự động tạo file .gitignore để bỏ qua các thư mục rác bin/, obj/, .vs/).

Owner: Chọn đúng tên tài khoản GitHub của bạn.

Repository name: Đặt tên trùng với tên Solution (ví dụ: Mini-SuperMarket-hotensinhvien).

Description: Nhập mô tả ngắn (ví dụ: Bài thực hành Buổi 1 - Lập trình Ứng dụng .NET Core).

Private repository: Bỏ tích chọn mục này để đặt chế độ Public (giảng viên có thể truy cập chấm bài).

Nhấn nút Create and Push. Chờ khoảng 5–10 giây để Visual Studio tự động tạo kho lưu trữ và đẩy toàn bộ mã nguồn lên GitHub.

Bước 3: Kiểm tra kết quả

Mở trình duyệt web, truy cập vào trang GitHub cá nhân của bạn và mở Repository vừa tạo.

Kiểm tra xem đã hiển thị đầy đủ thư mục MiniSupermarket.API, MiniSupermarket.WinForms, tệp .sln và nội dung trang chủ README.md hay chưa.

Copy đường dẫn URL trên thanh địa chỉ trình duyệt để nộp cho giảng viên.

Bước 4: Cập nhật code lên GitHub ở các lần sửa sau (hoặc Buổi 2, 3, 4)

Mỗi khi bạn làm thêm chức năng mới hoặc sửa code:

Mở cửa sổ Git Changes (Vào menu View  Git Changes).

Nhập ghi chú ngắn gọn về nội dung vừa làm vào ô Enter a message (ví dụ: Hoan thanh chuc nang tim kiem khach hang).

Nhấn nút Commit All (hoặc bấm mũi tên nhỏ cạnh nút đó chọn Commit All and Push).

Nếu chỉ bấm Commit All, nhấn tiếp biểu tượng mũi tên hướng lên (Push) ở góc trên cửa sổ Git Changes để đẩy lên GitHub.

Phần 3: Mẫu tệp README.md chuyên nghiệp

Copy toàn bộ đoạn mã dưới đây dán vào tệp README.md của bạn:

Markdown

\# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)





> \*\*Môn học:\*\* Lập trình Ứng dụng .NET Core (Mã môn: 229162)  

> \*\*Bài thực hành:\*\* Buổi 1 – Xây dựng RESTful Web API (In-Memory) \& Kết nối WinForms Client (CRUD)





\---





\## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

\* \*\*`MiniSupermarket.API` (Backend):\*\* Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).

\* \*\*`MiniSupermarket.WinForms` (Frontend Client):\*\* Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.





\---





\## 🛠️ 2. Công nghệ \& Công cụ Sử dụng

\* \*\*Ngôn ngữ lập trình:\*\* C# (.NET 8.0)

\* \*\*Backend:\*\* ASP.NET Core Web API, Controllers, In-Memory Data, LINQ

\* \*\*Frontend:\*\* Windows Forms App (.NET 8.0), `System.Net.Http.Json`

\* \*\*Kiểm thử API:\*\* Swagger UI (`Swashbuckle.AspNetCore`)

\* \*\*Môi trường phát triển:\*\* Visual Studio 2022 / 2026





\---





\## 📂 3. Cấu trúc Solution \& Các phân hệ đã hoàn thành

```text

Mini-SuperMarket-hotensinhvien/

│

├── MiniSupermarket.API/                # Dự án Backend Web API

│   ├── Models/

│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa

│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết

│   ├── Controllers/

│   │   ├── CategoriesController.cs     # API CRUD \& Tìm kiếm Nhóm hàng

│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm \& Kiểm tra trùng SĐT

│   └── Program.cs                      # Cấu hình dịch vụ \& Swagger UI

│

├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms

│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD \& Search)

│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD \& Search)

│

└── README.md                           # Tài liệu mô tả dự án

🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

Cách chạy đồng thời cả 2 Project trên Visual Studio

Mở tệp .sln bằng Visual Studio.

Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.

Chọn mục Startup Project  tích chọn Multiple startup projects.

Thiết lập cột Action cho cả 2 project thành Start:

MiniSupermarket.API  Start

MiniSupermarket.WinForms  Start

Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

Lưu ý: Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: https://localhost:7123/api/) tại FormCategoryManagement.cs và FormCustomerManagement.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.

👨‍💻 5. Tác giả

Họ tên sinh viên: \[Nguyễn Đức Trọng]

Mã sinh viên: \[2124110224]

Lớp học phần: \[CCQ2411G]

]



