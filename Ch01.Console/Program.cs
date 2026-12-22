using System;
using System.Collections.Generic;
using System.Linq;
using Ch01.Console.Domain;

namespace Ch01.ConsoleApp
{
    internal class Program
    {
        private const string SEPARATOR =
            "==============================================";

        static void Main(string[] args)
        {
            // TODO 1: Tạo câu lạc bộ
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("1. TAO CAU LAC BO");

            var club = Club.Create(
                "Tech Club",
                "Cau lac bo cong nghe"
            );

            global::System.Console.WriteLine($"Ten CLB: {club.Name}");

            // TODO 2: Tạo 3 thành viên và thêm vào CLB
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("2. THEM THANH VIEN");

            var member1 = Member.Create(
                "Nguyen Van An",
                "an@gmail.com",
                "SV001"
            );

            var member2 = Member.Create(
                "Tran Thi Binh",
                "binh@gmail.com",
                "SV002"
            );

            var member3 = Member.Create(
                "Le Van Cuong",
                "cuong@gmail.com",
                "SV003"
            );

            club.AddMember(member1);
            club.AddMember(member2);
            club.AddMember(member3);

            foreach (var member in club.Members)
            {
                global::System.Console.WriteLine(member.Name);
            }

            global::System.Console.WriteLine($"Tong thanh vien: {club.MemberCount()}");

            // TODO 3: Tạo sự kiện
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("3. TAO SU KIEN");

            var ev = Event.Create(
                club.Id,
                "Workshop AI",
                DateTime.Now.AddDays(7),
                50
            );

            global::System.Console.WriteLine($"Su kien: {ev.Title}");
            global::System.Console.WriteLine($"Suc chua: {ev.Capacity}");

            // TODO 4: Tạo 2 phiếu đăng ký
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("4. DANG KY SU KIEN");

            var registrations = new List<Registration>();

            if (ev.HasCapacity(registrations.Count))
            {
                registrations.Add(
                    Registration.Create(member1.Id, ev.Id)
                );
            }

            if (ev.HasCapacity(registrations.Count))
            {
                registrations.Add(
                    Registration.Create(member2.Id, ev.Id)
                );
            }

            global::System.Console.WriteLine(
                $"So luong dang ky: {registrations.Count}"
            );

            // TODO 5: Xác nhận đăng ký
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("5. XAC NHAN DANG KY");

            foreach (var registration in registrations)
            {
                registration.Confirm();
                global::System.Console.WriteLine(
                    $"Registration {registration.Id}: {registration.Status}"
                );
            }

            // TODO 6: Check-in một thành viên
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("6. CHECK-IN SU KIEN");

            var checkIns = new List<CheckIn>();

            var checkIn = CheckIn.Create(
                registrations[0],
                CheckInMethod.QrCode
            );

            checkIns.Add(checkIn);

            global::System.Console.WriteLine(checkIn.Summary());

            // BÁO CÁO
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("7. BAO CAO SU KIEN");

            global::System.Console.WriteLine(
                $"Dang ky: {registrations.Count}/{ev.Capacity}"
            );

            global::System.Console.WriteLine(
                $"So luot check-in: {checkIns.Count}"
            );

            global::System.Console.WriteLine("Danh sach thanh vien:");

            foreach (var member in club.Members)
            {
                bool hasCheckedIn = checkIns.Any(
                    c => registrations.Any(
                        r => r.MemberId == member.Id &&
                             r.Id == c.RegistrationId
                    )
                );

                global::System.Console.WriteLine(
                    $"{member.Name}: " +
                    (hasCheckedIn ? "Da check-in" : "Chua check-in")
                );
            }

            // TÙY CHỌN: Kiểm tra trạng thái cuối
            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("8. KIEM TRA VONG DOI");

            try
            {
                registrations[1].Cancel();
                registrations[1].Confirm();
            }
            catch (InvalidOperationException ex)
            {
                global::System.Console.WriteLine(ex.Message);
            }

            global::System.Console.WriteLine(SEPARATOR);
            global::System.Console.WriteLine("DEMO COMPLETE!");
        }
    }
}
