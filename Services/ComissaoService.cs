using TesteTecnicoCSharp.Models;

namespace TesteTecnicoCSharp.Services;

public class ComissaoService
{
    // Calcula a comissão de uma venda individual
    private decimal CalcularComissaoVenda(decimal valor)
    {
        if (valor < 100)
        {
            return 0; // Sem comissão
        }
        else if (valor < 500)
        {
            return valor * 0.01m; // 1% de comissão
        }
        else
        {
            return valor * 0.05m; // 5% de comissão
        }
    }

    // Retorna o percentual de comissão da venda
    private decimal ObterPercentualComissao(decimal valor)
    {
        if (valor < 100)
        {
            return 0;
        }
        else if (valor < 500)
        {
            return 1;
        }
        else
        {
            return 5;
        }
    }

    // Calcula comissões para todos os vendedores
    public List<ResultadoComissao> CalcularComissoes(VendasResponse vendas)
    {
        // Agrupa as vendas por vendedor
        var vendedoresAgrupados = vendas.Vendas
            .GroupBy(v => v.Vendedor)
            .ToList();

        var resultados = new List<ResultadoComissao>();

        // Para cada vendedor, calcula suas comissões
        foreach (var grupo in vendedoresAgrupados)
        {
            var resultado = new ResultadoComissao
            {
                Vendedor = grupo.Key,
                Detalhes = new List<DetalheComissao>()
            };

            decimal totalVendas = 0;
            decimal totalComissao = 0;

            // Processa cada venda do vendedor
            foreach (var venda in grupo)
            {
                decimal comissaoVenda = CalcularComissaoVenda(venda.Valor);
                decimal percentual = ObterPercentualComissao(venda.Valor);

                resultado.Detalhes.Add(new DetalheComissao
                {
                    Valor = venda.Valor,
                    Comissao = comissaoVenda,
                    Percentual = percentual
                });

                totalVendas += venda.Valor;
                totalComissao += comissaoVenda;
            }

            resultado.TotalVendas = totalVendas;
            resultado.TotalComissao = totalComissao;
            resultados.Add(resultado);
        }

        return resultados;
    }
}
