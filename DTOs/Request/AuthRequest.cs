using System.ComponentModel.DataAnnotations;

namespace quanlirapphim.DTOs.Request
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Tài khoản không được để trống")]
        [MinLength(5, ErrorMessage = "Tài khoản tối thiểu 5 ký tự")]
        public string TaiKhoan { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).+$",
            ErrorMessage = "Mật khẩu phải có chữ hoa, chữ thường, số và ký tự đặc biệt"
        )]
        public string MatKhau { get; set; }

        public string AnhDaiDien { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Ngày sinh không được để trống")]
        public DateTime NgaySinh { get; set; }

        public bool GioiTinh { get; set; }

        [Required(ErrorMessage = "CMND không được để trống")]
        [RegularExpression(@"^\d{9,12}$",
            ErrorMessage = "CMND/CCCD không hợp lệ")]
        public string CMND { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "SĐT không được để trống")]
        [RegularExpression(@"^(03|05|07|08|09)\d{8}$",
            ErrorMessage = "Số điện thoại không hợp lệ")]
        public string SDT { get; set; }

        public string DiaChi { get; set; }
    }

    public class LoginRequest
    {

        [Required(ErrorMessage = "Tài khoản không được để trống")]

        public string usename { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]

        public string password { get; set; }
    }
}