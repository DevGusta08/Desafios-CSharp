using System;

class Program
{
    static void Main()
    {
        Console.Write("Qual desafio quer rodar? ");
        string opcao = Console.ReadLine() ?? "";

        switch (opcao)
        {
            case "1":
                Desafio1.Executar();
                break;
            case "2":
                Desafio2.Executar();
                break;
            default:
                Console.WriteLine("Desafio não encontrado.");
                break;
        }
    }
}