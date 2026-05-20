namespace quanlirapphim.DTOs.Response
{
    public class MovieResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public string image { get; set; }
        public DateTime date { get; set; }
        public DateOnly formDate { get; set; }
        public DateOnly toDate { get; set; }
        public string actors { get; set; }
        public string author { get; set; }
        public string maker { get; set; }
        public int duration { get; set; }
        public int version { get; set; }
        public string trailer { get; set; }
        public string content { get; set; }
        public List<SlotResponse> slots { get; set; }
    }
}
