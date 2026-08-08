using TrabalhoEAD.Models;

namespace TrabalhoEAD.Controllers;

public sealed class ProdutoController
{
    private readonly List<Produto> _produtos = [];

    public void LimparCadastro() => _produtos.Clear();

    public void Cadastrar(string nome, decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(nome));

        if (preco <= 0)
            throw new ArgumentOutOfRangeException(nameof(preco), "O preço deve ser maior que zero.");

        _produtos.Add(new Produto(nome.Trim(), preco));
    }

    public ResumoProdutos ObterResumo()
    {
        if (_produtos.Count == 0)
            throw new InvalidOperationException("Não há produtos cadastrados.");

        return new ResumoProdutos(
            _produtos.MaxBy(produto => produto.Preco)!,
            _produtos.MinBy(produto => produto.Preco)!,
            _produtos.Average(produto => produto.Preco));
    }
}
