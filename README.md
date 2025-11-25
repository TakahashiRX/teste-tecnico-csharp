# Projeto Teste Dev 3.0

**Candidato:** Rodrigo Ribeiro Takahashi  
**Email:** rodrigortak@gmail.com

Resumo
------
Aplicação console em C# que implementa três funcionalidades solicitadas no teste técnico:

1. Cálculo de comissões por vendedor (regras por faixa de valor).
2. Gerenciamento simples de estoque com movimentações (entrada/saída) e histórico.
3. Cálculo de juros por atraso (2,5% ao dia) considerando data de vencimento.

O código foi escrito com foco em clareza e organização, utilizando classes, enums e serviços separados.

Estrutura do projeto
--------------------
- Models/        -> modelos (Venda, Produto, Movimentacao, etc.)
- Services/      -> lógica de negócio (ComissaoService, EstoqueService, JurosService)
- Enums/         -> tipos enumerados (TipoMovimentacao)
- Utils/         -> utilitários (DadosJson com os JSONs)
- Program.cs     -> menu interativo no console

Como executar
-------------
Pré-requisitos: .NET SDK instalado (projeto alvo: net7.0)

No terminal, dentro da pasta do projeto:

    dotnet run

Contato
-------
Rodrigo Ribeiro Takahashi
rodrigortak@gmail.com

