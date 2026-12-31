# ASM7.1 — Quản lý thông tin ứng tuyển (.NET 10 Windows Forms, 3-Layer + Repository & Unit of Work)

Ứng dụng Windows Forms (.NET 10) được tổ chức theo **mô hình 3 lớp (3-Layer Architecture: GUI / BLL / DAL + DTO)** kết hợp mẫu thiết kế **Repository** và **Unit of Work**, hỗ trợ đầy đủ tab **Design** trong Visual Studio.

## Kiến trúc & luồng phụ thuộc
```text
QuanLyUngTuyen.GUI  ──▶  QuanLyUngTuyen.BLL  ──▶  QuanLyUngTuyen.DAL
        │                        │                        │
        └────────────────────────┴────────────────────────┴──▶  QuanLyUngTuyen.DTO
```
- **Không có tham chiếu trực tiếp từ GUI sang DAL**.

## Cấu trúc solution (`QuanLyUngTuyen.slnx`)
- `QuanLyUngTuyen.DTO/` — Các đối tượng truyền dữ liệu (POCOs): `Candidate`, `Skill`, `Job`.
- `QuanLyUngTuyen.DAL/` — Tầng truy cập dữ liệu SQL Server (`Microsoft.Data.SqlClient`):
  - `Connection/DatabaseHelper.cs` — Đọc chuỗi kết nối `CandidatesDb` từ `App.config`.
  - `Repositories/Interfaces/` — `ICandidateRepository`, `ISkillRepository`, `IJobRepository`.
  - `Repositories/` — `RepositoryBase`, `CandidateRepository`, `SkillRepository`, `JobRepository` (dùng chung `SqlConnection` và `SqlTransaction` từ Unit of Work).
  - `UnitOfWork/` — `IUnitOfWork`, `IUnitOfWorkFactory`, `SqlUnitOfWork`, `SqlUnitOfWorkFactory` (quản lý transaction `BeginTransaction` / `Commit` / `Rollback` và tự động rollback nếu chưa commit khi `Dispose`).
- `QuanLyUngTuyen.BLL/` — Tầng nghiệp vụ:
  - `Interfaces/` — `ICandidateService`, `ISkillService`, `IJobService`, `IExportService`.
  - `Services/` — `CandidateService`, `SkillService`, `JobService`, `ExportService` (hỗ trợ cả constructor mặc định và DI qua `IUnitOfWorkFactory`, kiểm tra hợp lệ dữ liệu, kiểm tra trùng email, điều phối transaction qua Unit of Work, xuất file CSV UTF-8 BOM / TXT).
- `QuanLyUngTuyen.GUI/` — Tầng giao diện Windows Forms (`net10.0-windows`, startup project):
  - `App.config` — Cấu hình chuỗi kết nối SQL Server (`CandidatesDb`).
  - `Program.cs` — Điểm khởi chạy ứng dụng (`frmQuanLyUngVien`).
  - `Forms/frmQuanLyUngVien.{cs, Designer.cs, resx}` — Quản lý hồ sơ ứng viên & kỹ năng (`CheckedListBox`), menu **Chức năng → Tìm ứng viên phù hợp (Ctrl+F)**.
  - `Forms/frmTimUngVien.{cs, Designer.cs, resx}` — Tìm ứng viên phù hợp theo vị trí tuyển dụng & xuất file.
- `Database/`
  - `scriptSQL.sql` — Script gốc tạo bảng và dữ liệu ban đầu (`Candidate`, `Skill`, `CandidateSkill`, `Job`).
  - `SeedSampleData.sql` — Script tùy chọn (idempotent) thêm dữ liệu mẫu cho `CandidateSkill` và `Job`.

## Hướng dẫn cài đặt cơ sở dữ liệu
1. Mở SSMS và tạo database tên **`Candidates`** (nếu chưa có):
   ```sql
   CREATE DATABASE [Candidates];
   ```
2. Chạy file `Database/scriptSQL.sql`.
3. *(Tùy chọn)* Chạy thêm `Database/SeedSampleData.sql` để có dữ liệu mẫu cho `CandidateSkill` và `Job`.

## Cấu hình chuỗi kết nối
Mở `QuanLyUngTuyen.GUI/App.config` và chỉnh `connectionString` của `CandidatesDb` phù hợp với SQL Server của bạn:
- SQL Server Express: `Server=.\SQLEXPRESS;Database=Candidates;Trusted_Connection=True;TrustServerCertificate=True;`
- SQL Server mặc định: `Server=.;Database=Candidates;Trusted_Connection=True;TrustServerCertificate=True;`
- LocalDB: `Server=(localdb)\MSSQLLocalDB;Database=Candidates;Trusted_Connection=True;TrustServerCertificate=True;`

## Mở bằng Visual Studio (tab Design) & chạy ứng dụng
1. Mở `QuanLyUngTuyen.slnx` bằng Visual Studio.
2. Trong **Solution Explorer**, mở `QuanLyUngTuyen.GUI/Forms/` và nhấp đúp (hoặc chuột phải → **View Designer**) vào `frmQuanLyUngVien.cs` hoặc `frmTimUngVien.cs`.
3. Tất cả control đều nằm trong `InitializeComponent()` của `*.Designer.cs` và không bị khóa (`Locked`), có thể kéo thả, di chuyển, chỉnh sửa thoải mái trên tab **Design**.
4. Nhấn **F5** để chạy, hoặc dùng CLI:
   ```powershell
   dotnet restore QuanLyUngTuyen.slnx
   dotnet build QuanLyUngTuyen.slnx --no-restore
   dotnet run --project QuanLyUngTuyen.GUI\QuanLyUngTuyen.GUI.csproj
   ```
