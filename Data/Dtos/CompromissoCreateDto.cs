using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SimpleCrud.Data.Dtos
{
    public class CompromissoCreateDto
    {
        [Required]
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [Required]
        [JsonPropertyName("dataInicio")]
        public DateTime DataInicio { get; set; }
    }
}
