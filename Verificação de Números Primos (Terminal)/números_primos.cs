using System;
using System.Collections.Generic; // Necessário para usar List

class Program
{
    static void Main()
    {
        Console.Write("Digite um número limite: ");
        if (int.TryParse(Console.ReadLine(), out int limite))
        {
            List<int> primosEncontrados = new List<int>();

            for (int i = 2; i <= limite; i++)
            {
                if (EhPrimo(i))
                {
                    primosEncontrados.Add(i);
                }
            }

            // Exibe a lista de números encontrados
            Console.WriteLine($"\nOs números primos até {limite} são:");
            Console.WriteLine(string.Join(", ", primosEncontrados));
            
            // Exibe o total
            Console.WriteLine($"\nTotal: Existem {primosEncontrados.Count} números primos.");
        }
        else
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }

    static bool EhPrimo(int numero)
    {
        if (numero < 2) return false;
        if (numero == 2) return true;
        if (numero % 2 == 0) return false;

        for (int i = 3; i * i <= numero; i += 2)
        {
            if (numero % i == 0) return false;
        }
        return true;
    }
}