static class Desafio1
{
    public static void Executar()
    {
        Console. WriteLine("Deixe a primeira letra de cada palavra maiúscula em uma frase digitada.");
        Console.Write("Digite uma frase: ");
        string frase = Console.ReadLine() ?? "";
        string[] palavras = frase.Split(' ');
        // char Char = 'C';
        // String resultado = "" ?? " ";
        List<string> listaPalavrasTratadas = new List<string>();
        string palavrasTratadas = "" ?? ""; 
        foreach (string palavra in palavras)
        {
            char Char = char.ToUpper(palavra[0]);
            string restoDaFrase = palavra.Substring(1);
            palavrasTratadas = Char + restoDaFrase;
            Console.WriteLine("Palavras tratadas:");
            Console.WriteLine(palavrasTratadas);
            listaPalavrasTratadas.Add(palavrasTratadas);
        }
        Console.WriteLine("<<< Exibindo elementos da lista para ver se está tudo ok >>>");
        foreach (var elementos in listaPalavrasTratadas)
        {
            Console.WriteLine(elementos);
        }
        string fraseTratada = string.Join(" ", listaPalavrasTratadas);
        Console.WriteLine($"Sua frase cumprindo o objetivo é:\n{fraseTratada}");
    }
}
