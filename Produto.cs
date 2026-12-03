
using System;

public class Produto
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; private set; }

    public Produto(string nome, decimal preco, int quantidade)
    {
        Nome = nome;
        Preco = preco;
        Quantidade = quantidade;
    }

    public void AdicionarEstoque(int quantidade)
    {
        if (quantidade > 0)
        {
            Quantidade += quantidade;
            Console.WriteLine("Estoque atualizado com sucesso!");
        }
        else
        {
            Console.WriteLine("Quantidade invalida!");
        }
    }

    public void RemoverEstoque(int quantidade)
    {
        if (quantidade > 0 && quantidade <= Quantidade)
        {
            Quantidade -= quantidade;
            Console.WriteLine("Estoque removido com sucesso!");
        }
        else
        {
            Console.WriteLine("Quantidade invalida ou estoque insuficiente!");
        }
    }
}
