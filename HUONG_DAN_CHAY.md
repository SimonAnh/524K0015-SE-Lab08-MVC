# Chạy trên Visual Studio 2026 + LocalDB
## 1. Chuẩn bị
Trong Visual Studio Installer, chọn ASP.NET and web development và .NET desktop development; cài .NET Framework 4.8 targeting pack, .NET 8 SDK và SQL Server Express LocalDB. Dùng .NET 8 cho bài Core để tương thích source hiện có; MVC5/ReportViewer vẫn là .NET Framework 4.8. Không chuyển MVC5 thành ASP.NET Core.
Giải nén ZIP vào đường dẫn ngắn như `C:\SE\524K0015`. Chọn solution tương ứng, Restore NuGet rồi Build. Không mở bản trong ZIP trực tiếp. Với nhiều project, chuột phải project cần chạy → Set as Startup Project → F5.

## 2. LocalDB
Mở View → SQL Server Object Explorer → Add SQL Server → `(localdb)\MSSQLLocalDB`, Windows Authentication. Nếu instance chưa chạy: Developer PowerShell → `sqllocaldb start MSSQLLocalDB`. Mở New Query trên server và chạy SQL tương ứng bên dưới. Database mới của mỗi lab có tên riêng. SQL Lab3 kế thừa mẫu có thao tác reset bảng trong database Lab3: chỉ chạy trên database thực hành này.

| Lab | Tạo schema | Database |
|---|---|---|
| 3 | Lab03/StudentManagementApp/Database/Lab2_Database.sql | SchoolDB_524K0015_Lab3 |
| 6 | Lab06/Lab6Mvc/Database/Setup.sql | SchoolDB_524K0015_Lab6 |
| 7 | Lab07/Lab7Mvc/Database/SchoolDB.sql (chỉ một lần cho cả 3 app) | SchoolDB_524K0015_Lab7 |
| 8 | EF migrations, không chạy SQL Lab7 | SchoolDB_524K0015_Lab8 |

## 3. Lab 1, 3, 5
Lab1: chọn từng Exercise11–20 làm startup rồi F5. Máy tính hỗ trợ số nguyên với +, -, *, / và thứ tự toán tử chuẩn. Thử 2+3*4=14 và 1/0=Error; C để xóa. Canvas giữ nét khi che/mở cửa sổ.
Lab3: tạo DB rồi chạy StudentManagementApp, đăng nhập `user1 / password1` (tài khoản demo trong SQL mẫu). Mở từng màn hình, thử CRUD và GPA ngoài 0–4. Các form gọi BLL, SQL nằm ở DAL.
Lab5: chạy StudentForm và làm GIT_WORKFLOW.md. Phần lịch sử commit/cộng tác chỉ hoàn tất sau khi bạn làm với repo/tài khoản thật.

## 4. Lab 6
Chạy Setup.sql; chọn Lab6Mvc → startup, F5 với IIS Express. Trang /Report/Index nhận FromDate/ToDate, kiểm tra ngày bắt đầu ≤ kết thúc, xử lý khoảng trống và lọc bao gồm hai đầu mút. Nút Export RDLC PDF dùng report gốc trong Reports/StudentBirthDates.rdlc.
Trang /Account/Login dùng `anh524 / Lab524!Local`; CRUD của 5 entity yêu cầu đăng nhập. Đây là tài khoản demo với SHA-256 đơn giản, không phải hệ thống xác thực production. Trang report ngày sinh là bài Lab6b trong PDF; phần school CRUD/login được bổ sung theo DOCX tham khảo. Gói này dùng POCO + mapping EF6 cho SQL có sẵn, không kèm EDMX wizard. Nếu thầy yêu cầu ảnh EDMX, phải tạo model bằng Add → ADO.NET Entity Data Model → EF Designer from database rồi chụp lại trên Visual Studio.
Nếu thiếu template MVC5: cài thêm workload ASP.NET + thành phần .NET Framework project and item templates. Không chọn template Core cho project này.

## 5. Lab 7 Database First
Chạy SQL Lab7 trước; F5 Lab7Razor hoặc Lab7Mvc. Đã có entities/context và CRUD cho 5 bảng theo schema đề. SQL là nguồn định nghĩa schema; app không EnsureCreated hay migrate SQL khi khởi động.
Để thực hành reverse engineering thật: mở Developer PowerShell tại project, chạy `.\Scaffold-Database.ps1`. Script dùng connection string trong appsettings, ghi đè model/context. Sau khi scaffold, build lại và kiểm tra validation. Các DataAnnotations bổ sung thủ công có thể mất khi scaffold lại, nên giữ một bản trước khi chạy. Không khẳng định model kèm theo được tạo bằng wizard trên máy bạn.
Exercise4: chọn SchoolReports (net48) làm startup, F5, chọn khóa học hoặc All students, Load report; dùng toolbar ReportViewer để print/preview/export PDF. Chạy và xác nhận RDLC trên Windows.

## 6. Lab 8 Code First
Chọn Lab8Mvc hoặc Lab8Razor làm startup. Trong Developer PowerShell mở tại project muốn chạy:
```powershell
dotnet tool restore
dotnet ef database update
dotnet run
```
Đã kèm migration InitialCreate và snapshot cho cả hai project; chỉ cần áp dụng migration của một project khi dùng chung database. Hai app kèm cùng một migration ID và cùng schema nên có thể dùng chung DB; chỉ cần Update-Database từ một project. Không chạy Add-Migration InitialCreate lần nữa nếu migration đã có. SQL xuất từ migration nằm trong Database/schema.sql để xem/nộp, còn quy trình chính vẫn là Update-Database.
Sau tạo schema, dữ liệu trống là bình thường: tạo Department → Course; tạo Student → Enrollment. Instructor quản lý độc lập theo đề. FK trên UI là dropdown; xóa entity còn tham chiếu sẽ có thông báo.

## 7. Lab 9
Mở Test → Test Explorer → Run All cho UnitTests. Hoặc `dotnet test Lab09/UnitTests/UnitTests.csproj --logger trx` từ thư mục gốc.
CSV được copy vào output. BasicMath dùng double nên 2147483647 + 1 = 2147483648; không dùng expected int overflow sai như một số ví dụ trong đề. BankAccount dùng decimal, từ chối số tiền ≤0, giữ số dư khi thất bại.
Selenium: cài Chrome, mở LoginAutomation và chạy tests (cần mạng lần đầu để Selenium Manager lấy driver). Test mở file login.html cục bộ, kiểm tra 3 tài khoản đúng cùng tài khoản sai/rỗng. Trang tĩnh là ví dụ UI test, không dùng làm xác thực thật.

## 8. Lab 10 và báo cáo
Đọc Lab10/CLOUD_DEPLOYMENT.md. Docker cần SQL Server container, không dùng LocalDB bên trong Linux. Chưa có URL deployment thật cho tới khi bạn chạy trên host của mình.
Mỗi báo cáo ghi tách phần có source và phần còn phải xác minh. Bổ sung screenshot theo thứ tự từng bước, output F5, URL GitHub và deployment thật. Export PDF từ Word với Create bookmarks using Headings để giữ bookmark.

## 9. Lỗi thường gặp
Không kết nối SQL: kiểm tra instance và tên DB, đã chạy SQL đúng lab chưa. Thiếu SDK: cài .NET8, không nâng toàn bộ package EF lên major khác. Không chạy được net48: cài targeting pack 4.8 và workload desktop/web. NUxxxx: Restore NuGet với mạng có thể truy cập nuget.org. Với build từ terminal có lỗi MSBuild không thông báo rõ, thử `dotnet build PATH_TO_SOLUTION -m:1`.
