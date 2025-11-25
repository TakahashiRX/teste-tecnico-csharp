using TesteTecnicoCSharp.Models;

namespace TesteTecnicoCSharp.Services;

public class JurosService
{
    private const decimal TAXA_DIARIA = 2.5m; // 2,5% ao dia

    // Calcula quantos dias se passaram desde o vencimento
    private int CalcularDiasAtrasados(DateTime dataVencimento)
    {
        DateTime hoje = DateTime.Now;

        // Se ainda não venceu, retorna 0
        if (hoje <= dataVencimento)
        {
            return 0;
        }

        // Calcula a diferença de dias
        int diasAtrasados = (int)(hoje - dataVencimento).TotalDays;
        return diasAtrasados;
    }

    // Calcula o valor dos juros
    public decimal CalcularJuros(decimal valor, DateTime dataVencimento)
    {
        int diasAtrasados = CalcularDiasAtrasados(dataVencimento);

        if (diasAtrasados == 0)
        {
            return 0;
        }

        // Fórmula: juros = valor * (taxa / 100) * dias
        decimal juros = valor * (TAXA_DIARIA / 100) * diasAtrasados;
        return juros;
    }

    // Calcula o valor total (valor original + juros)
    public decimal CalcularValorTotal(decimal valor, DateTime dataVencimento)
    {
        decimal juros = CalcularJuros(valor, dataVencimento);
        return valor + juros;
    }

    // Retorna um objeto com todos os detalhes do cálculo
    public ResultadoJuros ObterDetalhesJuros(decimal valor, DateTime dataVencimento)
    {
        int diasAtrasados = CalcularDiasAtrasados(dataVencimento);
        decimal juros = CalcularJuros(valor, dataVencimento);

        var resultado = new ResultadoJuros
        {
            ValorOriginal = valor,
            DataVencimento = dataVencimento,
            DiasAtrasados = diasAtrasados,
            TaxaDiariaPercentual = TAXA_DIARIA,
            ValorJuros = juros,
            ValorTotal = valor + juros
        };

        return resultado;
    }
}
