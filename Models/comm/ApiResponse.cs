using Newtonsoft.Json;

namespace LoadExcel.Models.comm
{
    public class ApiResponse<T>
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("data")]
        public T Data { get; set; }

        [JsonProperty("action")]
        public int Action { get; set; }
    }
}
