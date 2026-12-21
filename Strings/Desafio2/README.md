# Desafio 2 – String

> Peça o nome e mostre em MAIÚSCULAS, minúsculas e quantos caracteres tem.

## Algoritmo lógico
1. Pede um nome
2. Converte o nome para maiúsculas e guarda em uma variável
3. Converte o nome para minúsculas e guarda em uma variável
4. Exibe o nome em maiúsculas e em minúsculas
5. Remove os espaços do nome
6. Conta e exibe o número de caracteres

## Diagrama
![Fluxograma do desafio 2](diagrama.png)

## Código
[desafio2.cs](desafio2.cs)

## Anotações

### Length
Propriedade que informa o tamanho de uma string ou de um array. Em strings, conta também os espaços. Alguns caracteres, como muitos emojis, contam como 2. Para esses casos, existe a classe `System.Globalization.StringInfo`.

**Molde**
```
variavel.Length
```
**Exemplo**
```csharp
string nome = "Gustavo";
Console.WriteLine(nome.Length); // 7
```

### Replace()
Troca todas as ocorrências de um caractere ou trecho por outro. Retorna uma nova string, pois strings em C# são imutáveis.

**Molde**
```
texto.Replace(antigo, novo)
```
**Exemplo**
```csharp
string nome = "Ana Lima";
Console.WriteLine(nome.Replace(" ", "")); // AnaLima
```

### ToUpper() e ToLower()
Convertem as letras para maiúsculas (`ToUpper`) ou minúsculas (`ToLower`). Retornam uma nova string, sem alterar a original.

**Molde**
```
texto.ToUpper()
texto.ToLower()
```
**Exemplo**
```csharp
string nome = "Gustavo";
Console.WriteLine(nome.ToUpper()); // GUSTAVO
Console.WriteLine(nome.ToLower()); // gustavo
```
