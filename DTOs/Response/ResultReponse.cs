using System.Text.Json.Serialization;

namespace quanlirapphim.DTOs.Response
{
    public class ResultResponse<T>
    {
        public bool success { get; set; }

        public string message { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; set; }
    }
}
