List<string> produtos = new List<string>();
string item = "";

while (true)
{
    Console.Write("Digite o nome do produto (ou 'fim' para encerrar): ");
    item = Console.ReadLine();

    if (item.ToLower() == "fim")
    {
        break;
    }

    produtos.Add(item);
}

produtos.Sort();

Console.WriteLine("\nProdutos em ordem alfabética que começam com a letra 'A':");
foreach (string produto in produtos)
{
    if (produto.StartsWith("A", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine($"- {produto}");
    }
}