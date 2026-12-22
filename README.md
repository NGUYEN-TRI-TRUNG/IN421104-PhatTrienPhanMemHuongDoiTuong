# Ch01 — Phân tích yêu cầu và Domain Modeling EduHub (starter)

Bài tập chương 1 của IN4211, chấm theo HĐ1.3 (bài tập chương). Liên quan CLO1, CLO4, CLO5.
Đề bài đầy đủ và rubric: `../de-bai.html`, `../rubric.html`.

## Cần làm

1. `docs/user-stories.md`: viết ít nhất 5 User Story, mỗi story có ít nhất 2 tiêu chí nghiệm thu, đủ 3 vai trò.
2. `docs/class-diagram.md`: vẽ sơ đồ lớp sơ bộ của 5 class (thuộc tính, khoá ngoại, bội số quan hệ).
3. `Ch01.Console/Domain/`: hoàn thiện 5 class `Member`, `Club`, `Event`, `Registration`, `CheckIn`
   theo các đoạn `// TODO` (private set, constructor private, factory `Create(...)`, ít nhất một method hành vi).
4. `Ch01.Console/Program.cs`: viết demo luồng tạo CLB, thêm thành viên, tạo sự kiện, đăng ký, xác nhận, check-in, báo cáo tham dự.
5. Nộp bài bằng Pull Request (xem mục Nộp bài).

Starter là bộ khung tuỳ chọn: bạn có thể tự tạo solution từ đầu với cấu trúc `Domain/` như đề bài.

## Chạy và build [em không biết thêm ảnh sao nên sao chép lệnh thẩy vào ạ]

```bash
dotnet build Ch01.Console.sln

PS C:\Users\LAPTOP\Documents\bài tập\Lập trình hướng đối tượng\IN421104-PhatTrienPhanMemHuongDoiTuong> dotnet build Ch01.Console.sln
Restore complete (0,6s)
  Ch01.Console net10.0 succeeded (0,2s) → Ch01.Console\bin\Debug\net10.0\Ch01.Console.dll

Build succeeded in 1,2s

dotnet run --project Ch01.Console
```
PS C:\Users\LAPTOP\Documents\bài tập\Lập trình hướng đối tượng\IN421104-PhatTrienPhanMemHuongDoiTuong> dotnet run --project Ch01.Console
==============================================
1. TAO CAU LAC BO
Ten CLB: Tech Club
==============================================
2. THEM THANH VIEN
Nguyen Van An
Tran Thi Binh
Le Van Cuong
Tong thanh vien: 3
==============================================
3. TAO SU KIEN
Su kien: Workshop AI
Suc chua: 50
==============================================
4. DANG KY SU KIEN
So luong dang ky: 2
==============================================
5. XAC NHAN DANG KY
Registration 82e3b9e0-6773-40de-ba8d-818c2ff1a6c7: Confirmed
Registration dea86b9f-2bed-4fa1-83c8-f62c30bded5e: Confirmed
==============================================
6. CHECK-IN SU KIEN
Check-in lúc 22/12/2026 06:38:33 bằng hình thức QrCode.
==============================================
7. BAO CAO SU KIEN
Dang ky: 2/50
So luot check-in: 1
Danh sach thanh vien:
Nguyen Van An: Da check-in
Tran Thi Binh: Chua check-in
Le Van Cuong: Chua check-in
==============================================
8. KIEM TRA VONG DOI
Chỉ có thể xác nhận phiếu đăng ký đang Pending.
==============================================
DEMO COMPLETE!

Starter build được ngay khi chưa làm (các class còn trống). Khi hoàn thành, chương trình phải in:
thông tin thành viên, thông tin CLB, thông tin sự kiện (số đăng ký / sức chứa), thông tin check-in và báo cáo tham dự.

## Nộp bài

```bash
git switch -c ch01/<MSSV>
git add .
git commit -m "feat(domain): add Member and Club"
git push -u origin ch01/<MSSV>
```

Mở Pull Request về `main`, tag giảng viên, mô tả đủ what, why, how to test.
Commit theo Conventional Commits (`type(scope): subject`), ít nhất 3 commit.

## Tài liệu tham khảo

- [C# classes](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes)
- [C# properties](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/properties)
- [C# constructors](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- [Conventional Commits](https://www.conventionalcommits.org/vi/v1.0.0/)
