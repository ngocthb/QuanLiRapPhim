namespace quanlirapphim.DTOs.Request
{
    public class AccountRequest
    {
        public string AnhDaiDien { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string CMND { get; set; }

        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
    }
}
