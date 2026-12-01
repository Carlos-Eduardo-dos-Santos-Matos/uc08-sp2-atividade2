double[] temperaturas = new double[7];
double soma = 0;

for (int i = 0; i < temperaturas.Length; i++)
{
    Console.Write($"Digite a temperatura do dia {i + 1} (°C): ");
    temperaturas[i] = double.Parse(Console.ReadLine());
}

foreach (double temp in temperaturas)
{
    soma += temp;
}

double media = soma / temperaturas.Length;
Console.WriteLine($"\nMédia das temperaturas da semana: {media:F2}°C");
Console.WriteLine("Temperaturas registradas acima da média:");

foreach (double temp in temperaturas)
{
    if (temp > media)
    {
        Console.WriteLine($"- {temp:F2}°C");
    }
}