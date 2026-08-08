using TrabalhoEAD.Models;

namespace TrabalhoEAD.Controllers;

public sealed class CaixaEletronicoController
{
    private const int LimiteSaquesInvalidos = 3;
    private readonly List<Operacao> _operacoes = [];
    private int _saquesInvalidosConsecutivos;

    public CaixaEletronicoController(decimal saldoInicial)
    {
        if (saldoInicial < 0)
            throw new ArgumentOutOfRangeException(nameof(saldoInicial));

        Saldo = saldoInicial;
    }

    public decimal Saldo { get; private set; }
    public IReadOnlyList<Operacao> Operacoes => _operacoes.AsReadOnly();
    public decimal TotalMovimentado => _operacoes.Sum(operacao => operacao.Valor);

    public ResultadoOperacao Depositar(decimal valor)
    {
        if (valor <= 0)
            return new ResultadoOperacao(false, "O depósito deve ter um valor positivo.");

        Saldo += valor;
        _operacoes.Add(new Operacao(TipoOperacao.Deposito, valor, DateTime.Now));
        _saquesInvalidosConsecutivos = 0;
        return new ResultadoOperacao(true, "Depósito realizado com sucesso.");
    }

    public ResultadoOperacao Sacar(decimal valor)
    {
        if (_saquesInvalidosConsecutivos >= LimiteSaquesInvalidos)
            return new ResultadoOperacao(false, "Limite de três saques inválidos consecutivos atingido.");

        if (valor <= 0 || valor > Saldo)
        {
            _saquesInvalidosConsecutivos++;
            return new ResultadoOperacao(false,
                $"Saque inválido. Tentativas restantes: {LimiteSaquesInvalidos - _saquesInvalidosConsecutivos}.");
        }

        Saldo -= valor;
        _saquesInvalidosConsecutivos = 0;
        _operacoes.Add(new Operacao(TipoOperacao.Saque, valor, DateTime.Now));
        return new ResultadoOperacao(true, "Saque realizado com sucesso.");
    }

    public ResultadoOperacao DesfazerUltimaOperacao()
    {
        if (_operacoes.Count == 0)
            return new ResultadoOperacao(false, "Não há operação para desfazer.");

        Operacao ultimaOperacao = _operacoes[^1];
        Saldo += ultimaOperacao.Tipo == TipoOperacao.Saque ? ultimaOperacao.Valor : -ultimaOperacao.Valor;
        _operacoes.RemoveAt(_operacoes.Count - 1);
        return new ResultadoOperacao(true, $"{ultimaOperacao.Tipo} desfeito com sucesso.");
    }
}
