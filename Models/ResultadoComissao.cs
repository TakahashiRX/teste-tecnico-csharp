namespace TesteTecnicoCSharp.Models;

public class ResultadoComissao
{
    public string Vendedor { get; set; }
    public decimal TotalVendas { get; set; }
    public decimal TotalComissao { get; set; }
    public List<DetalheComissao> Detalhes { get; set; } = new List<DetalheComissao>();
}
