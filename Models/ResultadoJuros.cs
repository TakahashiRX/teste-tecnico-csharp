namespace TesteTecnicoCSharp.Models;

public class ResultadoJuros
{
    public decimal ValorOriginal { get; set; }
    public DateTime DataVencimento { get; set; }
    public int DiasAtrasados { get; set; }
    public decimal TaxaDiariaPercentual { get; set; }
    public decimal ValorJuros { get; set; }
    public decimal ValorTotal { get; set; }
}
