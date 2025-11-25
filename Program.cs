using System.Text.Json;
using TesteTecnicoCSharp.Enums;
using TesteTecnicoCSharp.Models;
using TesteTecnicoCSharp.Services;
using TesteTecnicoCSharp.Utils;

namespace TesteTecnicoCSharp;

class Program
{
    static void Main(string[] args)
    {
        bool sair = false;

        while (!sair)
        {
            ExibirMenuPrincipal();
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    MenuComissoes();
                    break;
                case "2":
                    MenuEstoque();
                    break;
                case "3":
                    MenuJuros();
                    break;
                case "0":
                    sair = true;
                    Console.WriteLine("\nObrigado por usar o sistema!");
                    break;
                default:
                    Console.WriteLine("\nOpção inválida! Pressione Enter para continuar...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    // ============= MENU PRINCIPAL =============
    static void ExibirMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|       SISTEMA DE GESTÃO COMERCIAL            |");
        Console.WriteLine("|________________________________________________|");
        Console.WriteLine("| 1. Calcular Comissões de Vendedores           |");
        Console.WriteLine("| 2. Gerenciar Movimentações de Estoque         |");
        Console.WriteLine("| 3. Calcular Juros por Atraso de Pagamento     |");
        Console.WriteLine("| 0. Sair                                       |");
        Console.WriteLine("|________________________________________________|");
        Console.Write("\nEscolha uma opção: ");
    }

    // ============= MENU 1: COMISSÕES =============
    static void MenuComissoes()
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|         CÁLCULO DE COMISSÕES                 |");
        Console.WriteLine("|________________________________________________|\n");

        try
        {
            // Carrega o JSON
            string jsonVendas = DadosJson.ObterJsonVendas();

            // Desserializa o JSON
            var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var vendasResponse = JsonSerializer.Deserialize<VendasResponse>(jsonVendas, opcoes);

            if (vendasResponse == null || vendasResponse.Vendas == null || vendasResponse.Vendas.Count == 0)
            {
                Console.WriteLine("Nenhuma venda carregada!");
                Console.ReadLine();
                return;
            }

            // Calcula as comissões
            var comissaoService = new ComissaoService();
            var resultados = comissaoService.CalcularComissoes(vendasResponse);

            // Exibe os resultados
            ExibirResultadoComissoes(resultados);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao processar comissões: {ex.Message}");
        }

        Console.WriteLine("\nPressione Enter para voltar...");
        Console.ReadLine();
    }

    static void ExibirResultadoComissoes(List<ResultadoComissao> resultados)
    {
        decimal totalGeralVendas = 0;
        decimal totalGeralComissoes = 0;

        // Ordena por total de comissão (maior primeiro)
        var resultadosOrdenados = resultados.OrderByDescending(r => r.TotalComissao);

        foreach (var resultado in resultadosOrdenados)
        {
            totalGeralVendas += resultado.TotalVendas;
            totalGeralComissoes += resultado.TotalComissao;

            Console.WriteLine($"\n________________________________________________");
            Console.WriteLine($"| Vendedor: {resultado.Vendedor,-33}|");
            Console.WriteLine($"|________________________________________________|");
            Console.WriteLine($"| {"Valor da Venda",20} | {"Comissão",15} | {"Percentual",15} |");
            Console.WriteLine("|" + new string('_', 52) + "|");

            foreach (var detalhe in resultado.Detalhes)
            {
                string comissaoStr = detalhe.Comissao > 0 ? $"R$ {detalhe.Comissao:N2}" : "Sem comissão";
                Console.WriteLine($"| R$ {detalhe.Valor,17:N2} | {comissaoStr,15} | {detalhe.Percentual,14:N1}% |");
            }

            Console.WriteLine("|" + new string('_', 52) + "|");
            Console.WriteLine($"| Total de Vendas: R$ {resultado.TotalVendas:N2} | Total Comissão: R$ {resultado.TotalComissao:N2} |");
        }

        Console.WriteLine("\n________________________________________________");
        Console.WriteLine($"| TOTAL GERAL DE VENDAS: R$ {totalGeralVendas,23:N2} |");
        Console.WriteLine($"| TOTAL GERAL DE COMISSÕES: R$ {totalGeralComissoes,17:N2} |");
        Console.WriteLine("|________________________________________________|");
    }

    // ============= MENU 2: ESTOQUE =============
    static void MenuEstoque()
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|      GERENCIAMENTO DE ESTOQUE                |");
        Console.WriteLine("|________________________________________________|\n");

        try
        {
            // Carrega o JSON
            string jsonEstoque = DadosJson.ObterJsonEstoque();

            // Desserializa o JSON
            var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var estoqueResponse = JsonSerializer.Deserialize<EstoqueResponse>(jsonEstoque, opcoes);

            if (estoqueResponse == null || estoqueResponse.Estoque == null)
            {
                Console.WriteLine("Nenhum estoque carregado!");
                Console.ReadLine();
                return;
            }

            // Cria o serviço de estoque
            var estoqueService = new EstoqueService(estoqueResponse);

            bool voltarMenu = false;
            while (!voltarMenu)
            {
                ExibirMenuEstoque();
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        RealizarMovimentacao(estoqueService, estoqueResponse);
                        break;
                    case "2":
                        ConsultarEstoque(estoqueService, estoqueResponse);
                        break;
                    case "3":
                        ExibirHistoricoMovimentacoes(estoqueService);
                        break;
                    case "0":
                        voltarMenu = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Pressione Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao processar estoque: {ex.Message}");
            Console.ReadLine();
        }
    }

    static void ExibirMenuEstoque()
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|   MENU DE GERENCIAMENTO DE ESTOQUE           |");
        Console.WriteLine("|________________________________________________|");
        Console.WriteLine("| 1. Realizar Movimentação (Entrada/Saída)      |");
        Console.WriteLine("| 2. Consultar Estoque de um Produto            |");
        Console.WriteLine("| 3. Ver Histórico de Movimentações             |");
        Console.WriteLine("| 0. Voltar                                     |");
        Console.WriteLine("|________________________________________________|");
        Console.Write("\nEscolha: ");
    }

    static void RealizarMovimentacao(EstoqueService estoqueService, EstoqueResponse estoqueResponse)
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|        REALIZAR MOVIMENTAÇÃO                 |");
        Console.WriteLine("|________________________________________________|\n");

        // Exibe produtos disponíveis
        Console.WriteLine("Produtos Disponíveis:");
        Console.WriteLine(new string('_', 50));
        foreach (var produto in estoqueResponse.Estoque)
        {
            Console.WriteLine($"Código {produto.CodigoProduto}: {produto.DescricaoProduto} (Estoque: {produto.Estoque})");
        }
        Console.WriteLine();

        // Solicita o código do produto
        Console.Write("Digite o código do produto: ");
        if (!int.TryParse(Console.ReadLine(), out int codigoProduto))
        {
            Console.WriteLine("Código inválido!");
            Console.ReadLine();
            return;
        }

        // Solicita a quantidade
        Console.Write("Digite a quantidade: ");
        if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade <= 0)
        {
            Console.WriteLine("Quantidade inválida!");
            Console.ReadLine();
            return;
        }

        // Solicita o tipo de movimentação
        Console.WriteLine("\nTipo de Movimentação:");
        Console.WriteLine("1. Entrada");
        Console.WriteLine("2. Saída");
        Console.Write("Escolha: ");

        string tipoOpcao = Console.ReadLine();
        TipoMovimentacao tipo = tipoOpcao == "2" ? TipoMovimentacao.Saida : TipoMovimentacao.Entrada;

        // Solicita a descrição
        Console.Write("Digite uma descrição para a movimentação: ");
        string descricao = Console.ReadLine();

        try
        {
            // Realiza a movimentação
            var movimentacao = estoqueService.RealizarMovimentacao(codigoProduto, quantidade, tipo, descricao);
            var produto = estoqueService.BuscarProduto(codigoProduto);

            Console.WriteLine("\n________________________________________________");
            Console.WriteLine("| MOVIMENTAÇÃO REALIZADA COM SUCESSO!           |");
            Console.WriteLine("|________________________________________________|");
            Console.WriteLine($"| ID da Movimentação: {movimentacao.Id,-28}|");
            Console.WriteLine($"| Produto: {produto.DescricaoProduto,-37}|");
            Console.WriteLine($"| Tipo: {movimentacao.Tipo,-40}|");
            Console.WriteLine($"| Quantidade: {quantidade,-36}|");
            Console.WriteLine($"| Descrição: {descricao,-37}|");
            Console.WriteLine($"| Estoque Final: {produto.Estoque,-34}|");
            Console.WriteLine($"| Data/Hora: {movimentacao.Data:dd/MM/yyyy HH:mm:ss,-33}|");
            Console.WriteLine("|________________________________________________|");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nErro: {ex.Message}");
        }

        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadLine();
    }

    static void ConsultarEstoque(EstoqueService estoqueService, EstoqueResponse estoqueResponse)
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|      CONSULTAR ESTOQUE DE PRODUTO            |");
        Console.WriteLine("|________________________________________________|\n");

        // Exibe produtos disponíveis
        Console.WriteLine("Produtos Disponíveis:");
        Console.WriteLine(new string('_', 50));
        foreach (var produto in estoqueResponse.Estoque)
        {
            Console.WriteLine($"Código {produto.CodigoProduto}: {produto.DescricaoProduto} (Estoque: {produto.Estoque})");
        }
        Console.WriteLine();

        Console.Write("Digite o código do produto: ");
        if (!int.TryParse(Console.ReadLine(), out int codigoProduto))
        {
            Console.WriteLine("Código inválido!");
            Console.ReadLine();
            return;
        }

        try
        {
            var produto = estoqueService.BuscarProduto(codigoProduto);
            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado!");
                Console.ReadLine();
                return;
            }

            var historico = estoqueService.ObterHistoricoMovimentacoesPorProduto(codigoProduto);

            Console.WriteLine($"\n________________________________________________");
            Console.WriteLine($"| Produto: {produto.DescricaoProduto,-33}|");
            Console.WriteLine($"| Código: {produto.CodigoProduto,-38}|");
            Console.WriteLine($"| Estoque Atual: {produto.Estoque,-33}|");
            Console.WriteLine($"|________________________________________________|");

            if (historico.Count > 0)
            {
                Console.WriteLine("\nÚltimas Movimentações:");
                Console.WriteLine(new string('_', 50));
                foreach (var mov in historico.TakeLast(10))
                {
                    Console.WriteLine($"[ID: {mov.Id}] {mov.Tipo,-6} | Qtd: {mov.Quantidade,4} | {mov.Descricao}");
                }
            }
            else
            {
                Console.WriteLine("\nNenhuma movimentação realizada para este produto.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }

        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadLine();
    }

    static void ExibirHistoricoMovimentacoes(EstoqueService estoqueService)
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("|    HISTÓRICO DE MOVIMENTAÇÕES                |");
        Console.WriteLine("|________________________________________________|\n");

        var historico = estoqueService.ObterHistoricoMovimentacoes();

        if (historico.Count == 0)
        {
            Console.WriteLine("Nenhuma movimentação realizada ainda.");
        }
        else
        {
            Console.WriteLine($"Total de Movimentações: {historico.Count}\n");
            Console.WriteLine(new string('_', 110));
            Console.WriteLine($"| {"ID",5} | {"Tipo",7} | {"Produto",8} | {"Qtd",5} | {"Descrição",35} | {"Data/Hora",20} |");
            Console.WriteLine("|" + new string('_', 108) + "|");

            foreach (var mov in historico.TakeLast(20))
            {
                Console.WriteLine($"| {mov.Id,5} | {mov.Tipo,7} | {mov.CodigoProduto,8} | {mov.Quantidade,5} | {mov.Descricao,35} | {mov.Data:dd/MM/yyyy HH:mm,20} |");
            }
            
            Console.WriteLine(new string('_', 110));
        }

        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadLine();
    }

    // ============= MENU 3: JUROS =============
    static void MenuJuros()
    {
        Console.Clear();
        Console.WriteLine("________________________________________________");
        Console.WriteLine("| CÁLCULO DE JUROS POR ATRASO DE PAGAMENTO    |");
        Console.WriteLine("|________________________________________________|\n");

        try
        {
            // Solicita o valor da dívida
            Console.Write("Digite o valor da dívida (R$): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
                Console.ReadLine();
                return;
            }

            // Solicita a data de vencimento
            Console.Write("Digite a data de vencimento (dd/MM/yyyy): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataVencimento))
            {
                Console.WriteLine("Data inválida!");
                Console.ReadLine();
                return;
            }

            // Calcula os juros
            var jurosService = new JurosService();
            var resultado = jurosService.ObterDetalhesJuros(valor, dataVencimento);

            // Exibe o resultado
            ExibirResultadoJuros(resultado);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao calcular juros: {ex.Message}");
        }

        Console.WriteLine("\nPressione Enter para voltar...");
        Console.ReadLine();
    }

    static void ExibirResultadoJuros(ResultadoJuros resultado)
    {
        Console.WriteLine("\n________________________________________________");
        Console.WriteLine("|          RESULTADO DO CÁLCULO                |");
        Console.WriteLine("|________________________________________________|");
        Console.WriteLine($"| Valor Original: R$ {resultado.ValorOriginal,25:N2}|");
        Console.WriteLine($"| Data de Vencimento: {resultado.DataVencimento:dd/MM/yyyy,-28}|");
        Console.WriteLine($"| Data de Hoje: {DateTime.Now:dd/MM/yyyy,-35}|");
        Console.WriteLine($"| Dias em Atraso: {resultado.DiasAtrasados,-34}|");
        Console.WriteLine($"| Taxa Diária: {resultado.TaxaDiariaPercentual:N2}% {new string(' ', 32)}|");
        Console.WriteLine("|________________________________________________|");

        if (resultado.DiasAtrasados == 0)
        {
            Console.WriteLine("| Situação: EM DIA (Sem juros)                  |");
        }
        else
        {
            Console.WriteLine($"| Valor de Juros: R$ {resultado.ValorJuros,28:N2}|");
            Console.WriteLine($"| Valor Total a Pagar: R$ {resultado.ValorTotal,23:N2}|");
        }

        Console.WriteLine("|________________________________________________|");
    }
}
