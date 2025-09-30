using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maior_numero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1° passo - Variaveis
            int n1, n2, n3;

            // 2° passo - Entrada de dados

            Console.WriteLine("Digite um numero inteiro: ");
            n1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite outro numero inteiro: ");
            n2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite mais um numero inteiro: ");
            n3 = int.Parse(Console.ReadLine());

            // 3° passo - Saida de dados

            if (n1 > n2 && n1 > n3)
            {
                Console.Write($"O primeiro numero é maior, o numero é {n1}.");
            }
            else if (n2 > n1 && n2 > n3)
            {
                Console.Write($"O segundo numero é maior, o numero é {n2}.");
            }
            else if(n3 > n1 && n3 > n2)
            {
                Console.Write($"O terceiro numero é maior, o numero é {n3}.");
            }
            else
            {
                Console.Write($"Numero igual (=).");
            }
             
        }
    }
}
