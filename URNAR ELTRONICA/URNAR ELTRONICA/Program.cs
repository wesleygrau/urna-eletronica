using System;

class UrnaSimples
{
    static void Main()
    {
        // Variáveis para contar votos (começam em 0)
        int candidato1 = 0, candidato2 = 0, candidato3 = 0, nulo = 0, branco = 0, total = 0;

        string continuar = "sim"; // controla o loop

        while (continuar.ToLower() == "sim")
        {
            // Mostrar opções
            Console.WriteLine("=== URNA ===");
            Console.WriteLine("1 - Tiririca");
            Console.WriteLine("2 - Roberto");
            Console.WriteLine("3 - Cleitin");
            Console.WriteLine("4 - Voto Nulo");
            Console.WriteLine("5 - Voto em Branco");
            Console.WriteLine("Data e hora: " + DateTime.Now);
            Console.Write("Digite seu voto: ");

            int voto = int.Parse(Console.ReadLine());

            // Contabilizar o voto
            switch (voto)
            {
                case 1:
                    candidato1++;
                    break;
                case 2:
                    candidato2++;
                    break;
                case 3:
                    candidato3++;
                    break;
                case 4:
                    nulo++;
                    break;
                case 5:
                    branco++;
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            total++;

            Console.Write("Deseja continuar votando? (sim/não): ");
            continuar = Console.ReadLine();
            Console.WriteLine();
        }

        // Mostrar resultado final
        Console.WriteLine("===== RESULTADO FINAL =====");
        Console.WriteLine("Tiririca: " + candidato1);
        Console.WriteLine("Roberto: " + candidato2);
        Console.WriteLine("Cleitin: " + candidato3);
        Console.WriteLine("Votos Nulos: " + nulo);
        Console.WriteLine("Votos em Branco: " + branco);
        Console.WriteLine("Total de eleitores: " + total);
        Console.WriteLine("============================");
    }
}


