using System.ComponentModel.DataAnnotations;

namespace SimpleCrud.Data.Models
{
    public class Compromisso
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = String.Empty;

        public DateTime DataInicio { get; set; }

    }
}
