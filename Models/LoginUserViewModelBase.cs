using System.ComponentModel.DataAnnotations;

namespace APIFuncional.Models
{
    public class LoginUserViewModel
    {
        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        [EmailAddress(ErrorMessage = "O campo {0} deve ser um endereço de email válido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        [StringLength(100, ErrorMessage = "O campo {0} deve ter no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Password { get; set; }
    }
}