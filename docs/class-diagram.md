# Sơ đồ lớp sơ bộ — EduHub

Vẽ bằng Mermaid (hiển thị trực tiếp trên GitHub) hoặc xuất ảnh từ draw.io rồi đặt cạnh file này.
Ghi rõ thuộc tính chính, khoá ngoại (FK) và bội số quan hệ (1, *, 0..1).


classDiagram
    class Club {
        +Guid Id
        +string Name
        +string Description
        +string Status
        +DateTime CreatedAt
        +CreateEvent()
        +AddMember()
        +RemoveMember()
        +GetMembers()
    }

    class Event {
        +Guid Id
        +Guid ClubId
        +string Name
        +string Description
        +string Location
        +DateTime StartTime
        +DateTime EndTime
        +int MaxParticipants
        +Create()
        +Update()
        +Cancel()
        +IsFull()
    }

    class Member {
        +Guid Id
        +Guid ClubId
        +string StudentCode
        +string FullName
        +string Email
        +string Role
        +string Status
        +DateTime JoinedAt
        +ApplyToJoin()
        +Approve()
        +Reject()
        +LeaveClub()
    }

    class Registration {
        +Guid Id
        +Guid MemberId
        +Guid EventId
        +DateTime RegisteredAt
        +string Status
        +Register()
        +Cancel()
        +Confirm()
    }

    class CheckIn {
        +Guid Id
        +Guid RegistrationId
        +DateTime CheckInTime
        +string CheckInCode
        +string Status
        +CheckInEvent()
        +ValidateCode()
    }

    Club "1" --> "*" Event : tổ chức
    Club "1" --> "*" Member : quản lý
    Member "1" --> "*" Registration : đăng ký
    Event "1" --> "*" Registration : nhận đăng ký
    Registration "1" --> "0..1" CheckIn : xác nhận tham dự

```
