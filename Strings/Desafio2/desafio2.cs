static class Desafio2
{
    public static void Executar()
    {
        Console.WriteLine("Peça o nome e mostre em MAIÚSCULAS, minúsculas e quantos caracteres tem.");
        Console.Write("Digite um nome: ");
        string nome = Console.ReadLine() ?? "";

        string nomeMaiusculo = nome.ToUpper();
        string nomeMinusculo = nome.ToLower();
        Console.WriteLine($"O nome em Maiúsculo é: {nomeMaiusculo}!");
        Console.WriteLine($"O nome em Minúsculo é: {nomeMinusculo}!");
        string nomeSemEspaco = nome.Replace(" ", "").ToLower();

        Console.WriteLine($"Exibindo nome sem espaços para verificar se está tudo ok para a contagem:\n{nomeSemEspaco}");

        Console.Write("O número de caracteres é: ");
        Console.WriteLine(nomeSemEspaco.Length);
    }
}