using System.Text.Json.Serialization;

namespace SimpleCrud.Data.Dtos
{
    public class CompromissoUpdateDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("dataInicio")]
        public DateTime DataInicio { get; set; }
    }
}
