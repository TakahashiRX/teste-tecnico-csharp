using TesteTecnicoCSharp.Enums;
using TesteTecnicoCSharp.Models;

namespace TesteTecnicoCSharp.Services;

public class EstoqueService
{
    private List<Produto> produtos;
    private List<Movimentacao> movimentacoes;
    private int proximoId = 1;

    public EstoqueService(EstoqueResponse estoqueResponse)
    {
        produtos = estoqueResponse.Estoque;
        movimentacoes = new List<Movimentacao>();
    }

    // Realiza uma movimentação (entrada ou saída)
    public Movimentacao RealizarMovimentacao(int codigoProduto, int quantidade, TipoMovimentacao tipo, string descricao)
    {
        // Busca o produto
        var produto = BuscarProduto(codigoProduto);

        if (produto == null)
        {
            throw new Exception($"Produto com código {codigoProduto} não encontrado.");
        }

        // Valida se há estoque suficiente para saída
        if (tipo == TipoMovimentacao.Saida && produto.Estoque < quantidade)
        {
            throw new Exception($"Estoque insuficiente. Disponível: {produto.Estoque}, Solicitado: {quantidade}");
        }

        // Cria a movimentação
        var movimentacao = new Movimentacao
        {
            Id = proximoId++,
            CodigoProduto = codigoProduto,
            Quantidade = quantidade,
            Descricao = descricao,
            Data = DateTime.Now,
            Tipo = tipo == TipoMovimentacao.Entrada ? "Entrada" : "Saída"
        };

        // Atualiza o estoque do produto
        if (tipo == TipoMovimentacao.Entrada)
        {
            produto.Estoque += quantidade;
        }
        else
        {
            produto.Estoque -= quantidade;
        }

        movimentacoes.Add(movimentacao);

        return movimentacao;
    }

    // Busca um produto pelo código
    public Produto BuscarProduto(int codigoProduto)
    {
        return produtos.FirstOrDefault(p => p.CodigoProduto == codigoProduto);
    }

    // Obtém o estoque atual de um produto
    public int ObterEstoqueAtual(int codigoProduto)
    {
        var produto = BuscarProduto(codigoProduto);
        if (produto == null)
        {
            throw new Exception($"Produto com código {codigoProduto} não encontrado.");
        }
        return produto.Estoque;
    }

    // Retorna o histórico de movimentações
    public List<Movimentacao> ObterHistoricoMovimentacoes()
    {
        return movimentacoes;
    }

    // Retorna o histórico de movimentações de um produto específico
    public List<Movimentacao> ObterHistoricoMovimentacoesPorProduto(int codigoProduto)
    {
        return movimentacoes
            .Where(m => m.CodigoProduto == codigoProduto)
            .ToList();
    }

    // Obtém todos os produtos
    public List<Produto> ObterTodosProdutos()
    {
        return produtos;
    }
}
