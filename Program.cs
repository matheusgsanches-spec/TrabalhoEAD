using TrabalhoEAD.Controllers;
using TrabalhoEAD.Views;

ConsoleView consoleView = new();
ProdutoController produtoController = new();
CaixaEletronicoController caixaController = new(1000.00m);
AplicacaoController aplicacao = new(consoleView, produtoController, caixaController);

aplicacao.Executar();
