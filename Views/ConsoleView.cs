using System.Globalization;
using TrabalhoEAD.Models;

namespace TrabalhoEAD.Views;

public sealed class ConsoleView
{
    private static readonly CultureInfo CulturaBrasileira = new("pt-BR");

    public string MostrarMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("=== EXERCÍCIOS ===");
        Console.WriteLine("9 - Cadastro de produtos");
        Console.WriteLine("10 - Caixa eletrônico");
        Console.WriteLine("0 - Sair");
        return LerTexto("Escolha uma opção: ");
    }

    public string MostrarMenuCaixa()
    {
        Console.Clear();
        Console.WriteLine("=== CAIXA ELETRÔNICO ===");
        Console.WriteLine("1 - Consultar saldo");
        Console.WriteLine("2 - Depositar");
        Console.WriteLine("3 - Sacar");
        Console.WriteLine("4 - Extrato");
        Console.WriteLine("5 - Sair");
        Console.WriteLine("6 - Desfazer última operação");
        return LerTexto("Escolha uma opção: ");
    }

    public Produto LerProduto(int numero)
    {
        Console.WriteLine();
        string nome = LerTextoObrigatorio($"Nome do produto {numero}: ");
        decimal preco = LerDecimalPositivo($"Preço de {nome}: R$ ");
        return new Produto(nome, preco);
    }

    public decimal LerValor(string mensagem) => LerDecimalPositivo(mensagem);

    public void MostrarResumoProdutos(ResumoProdutos resumo)
    {
        Console.WriteLine("\n=== RESULTADO ===");
        Console.WriteLine($"Produto mais caro: {resumo.MaisCaro.Nome} - {FormatarMoeda(resumo.MaisCaro.Preco)}");
        Console.WriteLine($"Produto mais barato: {resumo.MaisBarato.Nome} - {FormatarMoeda(resumo.MaisBarato.Preco)}");
        Console.WriteLine($"Média dos preços: {FormatarMoeda(resumo.MediaPrecos)}");
    }

    public void MostrarSaldo(decimal saldo) => Console.WriteLine($"\nSaldo atual: {FormatarMoeda(saldo)}");

    public void MostrarExtrato(IReadOnlyList<Operacao> operacoes, decimal totalMovimentado, decimal saldo)
    {
        Console.Clear();
        Console.WriteLine("=== EXTRATO ===");

        if (operacoes.Count == 0)
            Console.WriteLine("Nenhuma operação realizada.");
        else
            foreach (Operacao operacao in operacoes)
                Console.WriteLine($"{operacao.DataHora:dd/MM/yyyy HH:mm:ss} | {operacao.Tipo,-8} | {FormatarMoeda(operacao.Valor)}");

        Console.WriteLine($"\nTotal movimentado no dia: {FormatarMoeda(totalMovimentado)}");
        Console.WriteLine($"Saldo final: {FormatarMoeda(saldo)}");
    }

    public void MostrarMensagem(string mensagem) => Console.WriteLine($"\n{mensagem}");

    public void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(true);
    }

    private static string LerTexto(string mensagem)
    {
        Console.Write(mensagem);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static string LerTextoObrigatorio(string mensagem)
    {
        string texto;
        do
        {
            texto = LerTexto(mensagem);
            if (string.IsNullOrWhiteSpace(texto))
                Console.WriteLine("O texto é obrigatório.");
        } while (string.IsNullOrWhiteSpace(texto));

        return texto;
    }

    private static decimal LerDecimalPositivo(string mensagem)
    {
        while (true)
        {
            string texto = LerTexto(mensagem);
            if ((decimal.TryParse(texto, NumberStyles.Number, CulturaBrasileira, out decimal valor)
                 || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor))
                && valor > 0)
                return valor;

            Console.WriteLine("Informe um valor positivo válido.");
        }
    }

    private static string FormatarMoeda(decimal valor) => valor.ToString("C", CulturaBrasileira);
}
