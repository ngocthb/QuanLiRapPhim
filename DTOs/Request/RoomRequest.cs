namespace quanlirapphim.DTOs.Request
{
    using System.ComponentModel.DataAnnotations;

    public class RoomRequest
    {
        [Required(ErrorMessage = "Tên phòng không được để trống")]
        [StringLength(50, ErrorMessage = "Tên phòng tối đa 50 ký tự")]
        public string name { get; set; }

        [Required(ErrorMessage = "Số hàng không được để trống")]
        [Range(1, 5, ErrorMessage = "Số hàng phải từ 1 đến 5")]
        public int row { get; set; }

        [Required(ErrorMessage = "Số cột không được để trống")]
        [Range(1, 8, ErrorMessage = "Số cột phải từ 1 đến 8")]
        public int column { get; set; }

        [Required(ErrorMessage = "Giá ghế không được để trống")]
        [Range(1000, 10000000, ErrorMessage = "Giá ghế không hợp lệ")]
        public decimal price { get; set; }
    }
}
