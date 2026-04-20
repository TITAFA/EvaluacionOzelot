using System.Linq;

namespace EvaluacionOzelot;

public static class Algoritmos
{
    public static bool EsPalindromo(string texto)
    {
        string limpio = new string(texto.Where(char.IsLetterOrDigit).ToArray()).ToLower();
        return limpio.SequenceEqual(limpio.Reverse());
    }

    public static void Fibonacci(int n)
    {
        long a = 0, b = 1;
        for (int i = 0; i < n; i++)
        {
            Console.Write($"{a} ");
            long temp = a; a = b; b = temp + b;
        }
        Console.WriteLine();
    }
}