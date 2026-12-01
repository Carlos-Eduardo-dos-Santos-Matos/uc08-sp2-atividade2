int pares = 0;
int impares = 0;
int numero = -1;

while (numero != 0)
{
    Console.Write("Digite um número inteiro (ou 0 para encerrar): ");
    numero = int.Parse(Console.ReadLine());

    if (numero != 0)
    {
        if (numero % 2 == 0)
        {
            pares++;
        }
        else
        {
            impares++;
        }
    }
}

Console.WriteLine($"\nQuantidade de números pares: {pares}");
Console.WriteLine($"Quantidade de números ímpares: {impares}");