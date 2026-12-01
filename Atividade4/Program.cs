Console.Write("Digite um número inteiro: ");
int numero = int.Parse(Console.ReadLine());
int divisores = 0;

for (int i = 1; i <= numero; i++)
{
    if (numero % i == 0)
    {
        divisores++;
    }
}

if (divisores == 2)
{
    Console.WriteLine($"O número {numero} É PRIMO (possui exatamente 2 divisores).");
}
else
{
    Console.WriteLine($"O número {numero} NÃO É PRIMO (possui {divisores} divisores).");
}