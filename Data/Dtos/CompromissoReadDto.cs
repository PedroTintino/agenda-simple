using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SimpleCrud.Data.Dtos
{
    public class CompromissoReadDto
    {
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("dataInicio")]
        public DateTime DataInicio { get; set; }
    }
}
