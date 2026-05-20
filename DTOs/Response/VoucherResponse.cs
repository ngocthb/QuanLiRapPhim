namespace quanlirapphim.DTOs.Response
{
    public class VoucherResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public string image { get; set; }
        public DateOnly formDate { get; set; }
        public DateOnly toDate { get; set; }
        public decimal discount { get; set; }
        public string content { get; set; }
    }
}
