namespace TesteTecnicoCSharp.Models;

public class Movimentacao
{
    public int Id { get; set; }
    public int CodigoProduto { get; set; }
    public int Quantidade { get; set; }
    public string Descricao { get; set; }
    public DateTime Data { get; set; }
    public string Tipo { get; set; } // "Entrada" ou "Saída"
}
