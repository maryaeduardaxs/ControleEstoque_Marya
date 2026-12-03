
using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static List<Produto> produtos = new List<Produto>()
    {
        new Produto("Teclado Gamer", 150.00m, 10),
        new Produto("Mouse Gamer", 80.00m, 15),
        new Produto("Headset Gamer", 200.00m, 5)
    };

    static void Main()
    {
        CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("================================");
            Console.WriteLine("      LOJA TECH - ESTOQUE");
            Console.WriteLine("================================");

            Console.ResetColor();

            Console.WriteLine("1 - Listar produtos");
            Console.WriteLine("2 - Adicionar estoque");
            Console.WriteLine("3 - Remover estoque");
            Console.WriteLine("4 - Cadastrar produto");
            Console.WriteLine("5 - Valor total do estoque");
            Console.WriteLine("0 - Sair");
            Console.Write("\nEscolha uma opcao: ");

            switch (Console.ReadLine())
            {
                case "1":
                    ListarProdutos();
                    break;

                case "2":
                    AlterarEstoque(true);
                    break;

                case "3":
                    AlterarEstoque(false);
                    break;

                case "4":
                    CadastrarProduto();
                    break;

                case "5":
                    ValorTotal();
                    break;

                case "0":
                    Console.WriteLine("Sistema encerrado!");
                    return;

                default:
                    Console.WriteLine("Opcao invalida!");
                    break;
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
    }

    static void ListarProdutos()
    {
        Console.WriteLine("\n--- PRODUTOS CADASTRADOS ---");

        for (int i = 0; i < produtos.Count; i++)
        {
            Produto p = produtos[i];

            Console.WriteLine(
                $"{i + 1} - {p.Nome} | " +
                $"Preco: {p.Preco:C} | " +
                $"Estoque: {p.Quantidade}"
            );
        }
    }

    static void AlterarEstoque(bool adicionar)
    {
        ListarProdutos();

        Console.Write("\nNumero do produto: ");

        if (!int.TryParse(Console.ReadLine(), out int numero)
            || numero < 1 || numero > produtos.Count)
        {
            Console.WriteLine("Produto invalido!");
            return;
        }

        Console.Write("Quantidade: ");

        if (!int.TryParse(Console.ReadLine(), out int quantidade)
            || quantidade <= 0)
        {
            Console.WriteLine("Quantidade invalida!");
            return;
        }

        Produto produto = produtos[numero - 1];

        if (adicionar)
            produto.AdicionarEstoque(quantidade);
        else
            produto.RemoverEstoque(quantidade);
    }

    static void CadastrarProduto()
    {
        Console.Write("Nome do produto: ");
        string nome = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome invalido!");
            return;
        }

        Console.Write("Preco: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal preco)
            || preco <= 0)
        {
            Console.WriteLine("Preco invalido!");
            return;
        }

        Console.Write("Quantidade inicial: ");

        if (!int.TryParse(Console.ReadLine(), out int quantidade)
            || quantidade < 0)
        {
            Console.WriteLine("Quantidade invalida!");
            return;
        }

        produtos.Add(new Produto(nome, preco, quantidade));

        Console.WriteLine("Produto cadastrado com sucesso!");
    }

    static void ValorTotal()
    {
        decimal total = 0;

        foreach (Produto produto in produtos)
        {
            total += produto.Preco * produto.Quantidade;
        }

        Console.WriteLine($"\nValor total do estoque: {total:C}");
    }
}
