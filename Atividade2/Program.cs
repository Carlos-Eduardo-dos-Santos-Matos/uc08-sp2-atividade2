Random random = new Random();
int numeroSecreto = random.Next(1, 101);
int palpite;

Console.WriteLine("Tente adivinhar o número secreto entre 1 e 100!");

do
{
    Console.Write("Digite seu palpite: ");
    palpite = int.Parse(Console.ReadLine());

    if (palpite > numeroSecreto)
    {
        Console.WriteLine("O palpite foi MAIOR que o número correto.");
    }
    else if (palpite < numeroSecreto)
    {
        Console.WriteLine("O palpite foi MENOR que o número correto.");
    }
    else
    {
        Console.WriteLine($"Parabéns! Você acertou o número {numeroSecreto}!");
    }
} while (palpite != numeroSecreto);