double[] temperaturas = new double[7];
double soma = 0;

for (int i = 0; i < temperaturas.Length; i++)
{
    Console.WriteLine("Digite a temperatura do dia " + (i + 1) + ":");
    temperaturas[i] = double.Parse(Console.ReadLine());
}

foreach (double temp in temperaturas)
{
    soma += temp;
}

double media = soma / temperaturas.Length;

Console.WriteLine("Média da semana: " + media);
Console.WriteLine("Temperaturas acima da média:");

foreach (double temp in temperaturas)
{
    if (temp > media)
        Console.WriteLine(temp);
}