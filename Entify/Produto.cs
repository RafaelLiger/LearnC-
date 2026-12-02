using System.ComponentModel.DataAnnotations;
namespace Entify;

public class Produto
{
    public int Id { get; set;}

    [Required]
    public string? Nome { get; set;}
    public decimal preco { get; set;}

}