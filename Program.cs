  class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;
        int numero;

        Console.WriteLine("CONTAGEM PARES E ÍMPARES (Digite 0 para parar)");

        // Loop while até digitar 0
        while (true)
        {
            Console.Write("Digite um número: ");
            numero = int.Parse(Console.ReadLine());

            // Para quando digitar 0
            if (numero == 0) break;

            // Conta pares (divisível por 2) ou ímpares
            if (numero % 2 == 0)
                pares++;
            else
                impares++;
        }

        // Resultados finais
        Console.WriteLine($"\nRESULTADO:");
        Console.WriteLine($"Pares: {pares}");
        Console.WriteLine($"Ímpares: {impares}");
        Console.WriteLine($"Total: {pares + impares}");
    }
}