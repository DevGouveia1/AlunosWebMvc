using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppMvcFuncional.Models
{
    public class Aluno
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "O campo {0} precisa ter entre {1} e {2} caracteres")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Nascimento")]
        [Column(TypeName = "date")]
        public DateTime DataNascimento { get; set; }


        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [StringLength(60, ErrorMessage = "O campo {0} precisa ter no máximo {1} caracteres")]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "O campo {0} está em formato inválido.")]

        public string? Email { get; set; }


        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [Display(Name = "Confirme o e-mail")]
        [Compare("Email", ErrorMessage = "Os e-mails informados não são identicos")]
        [NotMapped]
        public string? EmailConfirmacao { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [RegularExpression(@"^\(?\d{2}\)?\s?9\d{4}-?\d{4}$", ErrorMessage = "Digite um celular válido. Ex: (11) 91234-5678")]
        public string? Telefone { get; set; }


        [NotMapped]
        public string TelefoneFormatado
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Telefone))
                    return "";

                var tel = new string(Telefone.Where(char.IsDigit).ToArray());

                if (tel.Length == 11)
                    return $"({tel.Substring(0, 2)}) {tel.Substring(2, 5)}-{tel.Substring(7, 4)}";

                if (tel.Length == 10)
                    return $"({tel.Substring(0, 2)}) {tel.Substring(2, 4)}-{tel.Substring(6, 4)}";

                return Telefone;
            }
        }


    }
}
