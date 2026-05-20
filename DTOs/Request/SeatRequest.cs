namespace quanlirapphim.DTOs.Request
{
    public class SeatRequest
    {
        public string roomId { get; set; }
        public int totalSeat { get; set; }
        public int row { get; set; }
        public int column { get; set; }
        public decimal price { get; set; }
    }

    public class UpdateSeatRequest
    {
        public string seatId { get; set; }
        public int type { get; set; }
        public decimal price { get; set; }
    }
}
