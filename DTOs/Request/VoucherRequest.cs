namespace quanlirapphim.DTOs.Request
{
    public class VoucherRequest
    {
        public string name { get; set; }
        public string image { get; set; }
        public DateOnly formDate { get; set; }
        public DateOnly toDate { get; set; }
        public decimal discount { get; set; }
        public string content { get; set; }


        //[Required(ErrorMessage = "Hình ảnh không được để trống")]
        //public string image { get; set; }

        //[Required(ErrorMessage = "Ngày bắt đầu không được để trống")]
        //public DateOnly formDate { get; set; }

        //[Required(ErrorMessage = "Ngày kết thúc không được để trống")]
        //public DateOnly toDate { get; set; }

        //[Required(ErrorMessage = "Giảm giá không được để trống")]
        //[Range(0, 100,
        //    ErrorMessage = "Giảm giá phải từ 0 đến 100")]
        //public decimal discount { get; set; }

        //[Required(ErrorMessage = "Nội dung không được để trống")]
        //[MinLength(5,
        //    ErrorMessage = "Nội dung tối thiểu 5 ký tự")]
        //[MaxLength(500,
        //    ErrorMessage = "Nội dung tối đa 500 ký tự")]
        //public string content { get; set; }
    }
}
