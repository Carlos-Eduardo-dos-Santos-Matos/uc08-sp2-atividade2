int soma = 0;
int numero = 0;

while (numero >= 0)
{
    Console.Write("Digite um número positivo para somar (ou negativo para sair): ");
    numero = int.Parse(Console.ReadLine());

    if (numero >= 0)
    {
        soma += numero;
    }
}

Console.WriteLine($"\nA soma total dos números positivos digitados é: {soma}");