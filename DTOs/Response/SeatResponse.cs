namespace quanlirapphim.DTOs.Response
{
    public class SeatResponse
    {
        public string id { get; set; }
        public string row { get; set; }
        public string column { get; set; }
        public int type { get; set; }

        public bool status { get; set; }
        public decimal price { get; set; }

    }
}
