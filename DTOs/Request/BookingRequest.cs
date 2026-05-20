namespace quanlirapphim.DTOs.Request
{
    public class BookingRequest
    {
        public string userId { get; set; }
        public string? staffId { get; set; }
        public string? voucherId { get; set; }
        public List<string> seatId { get; set; }
    }
}
