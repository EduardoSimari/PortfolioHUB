using System;

namespace JogoAdivinhacao
{
    /// <summary>
    /// Jogo de adivinhação: o computador sorteia um número de 1 a 100 e o jogador tenta acertar.
    /// Autor: Eduardo Simari
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== JOGO DE ADIVINHAÇÃO ===");
            Console.WriteLine("Pense rápido: estou pensando em um número entre 1 e 100.\n");

            Random random = new Random();
            int numeroSecreto = random.Next(1, 101);
            int tentativas = 0;
            int palpite = 0;
            const int MAX_TENTATIVAS = 7;

            while (palpite != numeroSecreto && tentativas < MAX_TENTATIVAS)
            {
                Console.Write($"Tentativa {tentativas + 1}/{MAX_TENTATIVAS} - Seu palpite: ");

                if (!int.TryParse(Console.ReadLine(), out palpite))
                {
                    Console.WriteLine("Por favor, digite um número válido.\n");
                    continue;
                }

                tentativas++;

                if (palpite < numeroSecreto)
                {
                    Console.WriteLine("⬆️  Maior! Tente um número maior.\n");
                }
                else if (palpite > numeroSecreto)
                {
                    Console.WriteLine("⬇️  Menor! Tente um número menor.\n");
                }
                else
                {
                    Console.WriteLine($"\n🎉 PARABÉNS! Você acertou em {tentativas} tentativa(s)!");
                }
            }

            if (palpite != numeroSecreto)
            {
                Console.WriteLine($"\n😢 Você perdeu! O número era {numeroSecreto}.");
            }

            Console.WriteLine("\nObrigado por jogar!");
        }
    }
}
