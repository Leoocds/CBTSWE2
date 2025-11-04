using System.ComponentModel.DataAnnotations;


namespace GerenciamentoProd.Models
{
    public class Produto
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100, ErrorMessage = "Nome pode ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;


        [StringLength(1000)]
        public string? Descricao { get; set; }


        [Required(ErrorMessage = "Preço é obrigatório")]
        [Range(0.01, 1000000, ErrorMessage = "Preço deve ser maior que 0")]
        public decimal Preco { get; set; }


        [Required(ErrorMessage = "Quantidade em estoque é obrigatória")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantidade inválida")]
        [Display(Name = "Quantidade em Estoque")]
        public int QntdEstoque { get; set; }
    }
}