using System.ComponentModel.DataAnnotations;

namespace APIFuncional.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="O campo {0} é obrigatório.")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O campo {0} deve ser um valor positivo.")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        public int QuantidadeEstoque { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        public string? Descricao { get; set; }
    }
}
