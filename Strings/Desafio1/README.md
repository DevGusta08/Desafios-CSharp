# Desafio 1 – String

> Deixe a primeira letra de cada palavra maiúscula em uma frase digitada.

## Algoritmo lógico
1. Recebe uma frase
2. Separa as palavras
3. Pra cada palavra:
    1. Transforma a primeira letra em maiúscula
4. Junta as palavras
5. Exibe a frase

## Diagrama
![Fluxograma do desafio 1](diagrama.png)

## Código
[desafio5.cs](desafio5.cs)

## Anotações

### Substring
Retorna uma nova string a partir do índice informado (a contagem começa em 0).

**Molde**
```
texto.Substring(indice);
```

**Exemplo**
```csharp
string palavra = "Gustavo";
string parte = palavra.Substring(3);   // "tavo"
```

### Split
Método de string que separa o texto usando um separador e retorna um array com as partes.

**Molde**
```
Tipo[] partes = texto.Split(separador);
```

**Exemplo**
```csharp
string[] palavras = frase.Split(' ');
```

### Add
Adiciona um elemento ao final de uma lista. O elemento precisa ser do mesmo tipo. Array não tem `Add`.

**Molde**
```
lista.Add(item);
```

**Exemplo**
```csharp
nomes.Add("Gustavo");
```

### Array
O tamanho é fixo (estrutura estática), mas os valores podem ser modificados.

**Molde**
```
Tipo[] nome = new Tipo[tamanho];
```

**Exemplo**
```csharp
string[] nomes = new string[3];
nomes[0] = "Gustavo";   // preencheu 1 das 3 posições
```

### List
O tamanho pode aumentar e diminuir (estrutura dinâmica), e os valores podem ser modificados. O exemplo cria uma lista já com dois nomes.

**Molde**
```
List<Tipo> nome = new List<Tipo>();
```

**Exemplo**
```csharp
List<string> nomes = new List<string> { "Ana", "João" };
```

### Variáveis e laços
Declare a variável antes do laço quando precisar acumular um valor entre as voltas ou usá-lo depois. Se for usada só em uma volta, declare dentro.

### foreach
Percorre os elementos de um array ou lista, um por vez, repetindo a ação.

**Molde**
```
foreach (Tipo item in colecao)
{
    // ação
}
```

**Exemplo**
```csharp
foreach (string palavra in palavras)
{
    Console.WriteLine(palavra);
}
```

### for
Usa um contador e uma condição. No exemplo, `i` começa em 0 e, enquanto for menor que 10, executa a ação e soma 1.

**Molde**
```
for (início; condição; passo)
{
    // ação
}
```

**Exemplo**
```csharp
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
}
```

### Join
Junta os itens de uma lista ou array em uma única string, colocando o separador entre eles.

**Molde**
```
string resultado = string.Join("separador", lista);
```

**Exemplo**
```csharp
List<string> palavras = new List<string> { "bom", "dia", "oi" };
string novaFrase = string.Join(" ", palavras);   // "bom dia oi"
```
