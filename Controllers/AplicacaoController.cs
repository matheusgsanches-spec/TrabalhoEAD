using TrabalhoEAD.Models;
using TrabalhoEAD.Views;

namespace TrabalhoEAD.Controllers;

public sealed class AplicacaoController(
    ConsoleView view,
    ProdutoController produtoController,
    CaixaEletronicoController caixaController)
{
    private const int QuantidadeProdutos = 5;

    public void Executar()
    {
        while (true)
        {
            switch (view.MostrarMenuPrincipal())
            {
                case "9":
                    ExecutarCadastroProdutos();
                    break;
                case "10":
                    ExecutarCaixaEletronico();
                    break;
                case "0":
                    return;
                default:
                    view.MostrarMensagem("Opção inválida.");
                    view.Pausar();
                    break;
            }
        }
    }

    private void ExecutarCadastroProdutos()
    {
        produtoController.LimparCadastro();
        Console.Clear();
        Console.WriteLine("=== CADASTRO DE PRODUTOS ===");

        for (int numero = 1; numero <= QuantidadeProdutos; numero++)
        {
            Produto produto = view.LerProduto(numero);
            produtoController.Cadastrar(produto.Nome, produto.Preco);
        }

        view.MostrarResumoProdutos(produtoController.ObterResumo());
        view.Pausar();
    }

    private void ExecutarCaixaEletronico()
    {
        bool executando = true;
        while (executando)
        {
            switch (view.MostrarMenuCaixa())
            {
                case "1":
                    view.MostrarSaldo(caixaController.Saldo);
                    view.Pausar();
                    break;
                case "2":
                    ExibirResultado(caixaController.Depositar(view.LerValor("\nValor do depósito: R$ ")));
                    break;
                case "3":
                    ExibirResultado(caixaController.Sacar(view.LerValor("\nValor do saque: R$ ")));
                    break;
                case "4":
                    view.MostrarExtrato(caixaController.Operacoes, caixaController.TotalMovimentado, caixaController.Saldo);
                    view.Pausar();
                    break;
                case "5":
                    executando = false;
                    break;
                case "6":
                    ExibirResultado(caixaController.DesfazerUltimaOperacao());
                    break;
                default:
                    view.MostrarMensagem("Opção inválida.");
                    view.Pausar();
                    break;
            }
        }
    }

    private void ExibirResultado(ResultadoOperacao resultado)
    {
        view.MostrarMensagem(resultado.Mensagem);
        if (resultado.Sucesso)
            view.MostrarSaldo(caixaController.Saldo);
        view.Pausar();
    }
}
