# User Stories — EduHub

Viết ít nhất 5 User Story, đủ 3 vai trò (Sinh viên, Ban CLB, Admin).
Mỗi story có ít nhất 2 tiêu chí nghiệm thu (Given/When/Then hoặc gạch đầu dòng).

## US-01 · Sinh viên: <Đăng kí tham gia CLB>

Là [Sinh viên], tôi muốn [Đăng kí CLB], để [tham gia hoạt động CLB].

- Tiêu chí 1: Đăng kí thành công
    Given [Sinh viên đã đăng nhập và CLB đã mở đăng kí thành viên]
    When [Sinh viên chọn CLB và yêu cầu tham gia] 
    Then [Hệ thống lưu phiếu chờ duyệt và thông báo thành công]
- Tiêu chí 2: Đăng kí trùng
    Given [Sinh viên đã gửi yêu cầu tham gia trước đó] 
    When [Sinh viên tiếp tục gửi yêu cầu cùng CLB] 
    Then [Hệ thống thông báo đã tồn tại và ko tạo tham gia mới]

## US-02 · Sinh viên: <Đăng kí tham gia sự kiện>
Là [Sinh viên], tôi muốn [Đăng kí sự kiện CLB], để [tham gia các sự kiện CLB tổ chức].

- Tiêu chí 1: Đăng kí sự kiện thành công
    Given [Sinh viên đã đăng nhập và sự kiện vẫn còn thời gian đăng ký,chưa đủ số lượng người tham gia]
    When [Sinh viên chọn đăng ký tham gia sự kiện] 
    Then [Hệ thống lưu thông tin đăng ký và thông báo đăng ký thành công]
- Tiêu chí 2: Sự kiện hết chỗ 
    Given [Sự kiện đã đạt số lượng người tham gia tối đa] 
    When [Sinh viên gửi yêu cầu đăng ký tham gia] 
    Then [Hệ thống từ chối đăng ký và thông báo sự kiện đã đủ số lượng người tham gia]

## US-03 · Sinh viên: <Check-in sự kiện>
Là [Sinh viên], tôi muốn [check-in khi tham dự], để [xác nhận sự có mặt của mình tại sự kiện].

- Tiêu chí 1: Check-in thành công
    Given [Sinh viên đã đăng ký sự kiện và sự kiện đang trong thời gian cho phép check-in]
    When [Sinh viên thực hiện check-in bằng mã xác nhận hợp lệ] 
    Then [Hệ thống ghi nhận thời gian tham dự và cập nhật trạng thái thành đã check-in]
- Tiêu chí 2: Check-in không hợp lệ
    Given [Sinh viên chưa đăng ký sự kiện hoặc mã check-in không hợp lệ] 
    When [Sinh viên thực hiện check-in] 
    Then [Hệ thống từ chối thao tác và thông báo không đủ điều kiện check-in]

## US-04 · Ban CLB: <Tạo sự kiện>
Là [Ban CLB], tôi muốn [tạo SK mới], để [thông báo và tổ chức các hoạt động dành cho thành viên CLB].

- Tiêu chí 1: Tạo sự kiện thành công
    Given [Ban CLB đã đăng nhập và có quyền quản lý sự kiện của câu lạc bộ]
    When [Ban CLB nhập đầy đủ tên sự kiện, thời gian, địa điểm, số lượng tham gia và lưu thông tin] 
    Then [Hệ thống tạo sự kiện mới và hiển thị sự kiện trong danh sách quản lý]
- Tiêu chí 2: Thông tin sự kiện không hợp lệ
    Given [Ban CLB nhập thiếu thông tin bắt buộc hoặc thời gian kết thúc trước thời gian bắt đầu] 
    When [Ban CLB nhấn nút tạo sự kiện] 
    Then [Hệ thống không tạo sự kiện và hiển thị thông báo về các thông tin cần chỉnh sửa]

## US-05 · Ban CLB: <Xem danh sách thành viên>
Là [Ban CLB], tôi muốn [xem danh sách thành viên của CLB], để [theo dõi thông tin và quản lý hoạt động của các thành viên].

- Tiêu chí 1: Xem danh sách thành công
    Given [Ban CLB đã đăng nhập và có quyền quản lý câu lạc bộ]
    When [Ban CLB truy cập chức năng quản lý thành viên] 
    Then [Hệ thống hiển thị danh sách thành viên cùng các thông tin cơ bản như họ tên, mã sinh viên và trạng thái thành viên]
- Tiêu chí 2: Không có quyền truy cập
    Given [Người dùng không thuộc Ban CLB hoặc không có quyền quản lý câu lạc bộ] 
    When [Người dùng truy cập chức năng xem danh sách thành viên] 
    Then [Hệ thống từ chối truy cập và thông báo người dùng không có quyền thực hiện chức năng này]
