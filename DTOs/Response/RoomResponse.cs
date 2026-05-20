namespace quanlirapphim.DTOs.Response
{
    public class RoomResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public int totalSeat { get; set; }
    }

    public class RoomSeatResponse
    {
        public string name { get; set; }
        public int totalSeat { get; set; }

        public List<SeatResponse> seats { get; set; }

    }
}
