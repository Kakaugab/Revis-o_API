using System.ComponentModel.DataAnnotations;

namespace Uniaraxa.Domain.Entities;

public class Jogo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O gênero é obrigatório.")]
    public string Genero { get; set; } = string.Empty;

    [Range(1950, 2100, ErrorMessage = "Ano de lançamento inválido.")]
    public int AnoLancamento { get; set; }

    [Required(ErrorMessage = "A desenvolvedora é obrigatória.")]
    public string Desenvolvedora { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "O preço não pode ser negativo.")]
    public decimal Preco { get; set; }

    public bool Ativo { get; set; }
}