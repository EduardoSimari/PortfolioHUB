using System;

namespace Calculadora
{
    /// <summary>
    /// Calculadora simples em C# - operações básicas via console.
    /// Autor: Eduardo Simari
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CALCULADORA EM C# ===");
            Console.WriteLine("Autor: Eduardo Simari\n");

            bool continuar = true;

            while (continuar)
            {
                Console.Write("Digite o primeiro número: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("Digite a operação (+, -, *, /): ");
                string operacao = Console.ReadLine();

                Console.Write("Digite o segundo número: ");
                double num2 = double.Parse(Console.ReadLine());

                double resultado = 0;
                bool operacaoValida = true;

                switch (operacao)
                {
                    case "+":
                        resultado = num1 + num2;
                        break;
                    case "-":
                        resultado = num1 - num2;
                        break;
                    case "*":
                        resultado = num1 * num2;
                        break;
                    case "/":
                        if (num2 == 0)
                        {
                            Console.WriteLine("ERRO: Não é possível dividir por zero!");
                            operacaoValida = false;
                        }
                        else
                        {
                            resultado = num1 / num2;
                        }
                        break;
                    default:
                        Console.WriteLine("Operação inválida!");
                        operacaoValida = false;
                        break;
                }

                if (operacaoValida)
                {
                    Console.WriteLine($"\nResultado: {num1} {operacao} {num2} = {resultado}\n");
                }

                Console.Write("Deseja fazer outra conta? (s/n): ");
                string resposta = Console.ReadLine();
                continuar = resposta.ToLower() == "s";
                Console.WriteLine();
            }

            Console.WriteLine("Obrigado por usar a calculadora!");
        }
    }
}
