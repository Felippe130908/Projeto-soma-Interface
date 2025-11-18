using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qual_o_maior_número
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1° passo - entrada
            float num1, num2, num3;

            // 2° passo - declarar as variaveis 
            Console.WriteLine("Dígite seu primeiro número: ");
            num1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Dígite seu segundo número: ");
            num2 = float.Parse(Console.ReadLine());

            Console.WriteLine("Dígite seu terceiro número: ");
            num3 = float.Parse(Console.ReadLine());

            // 3° passo - saida de dados
            if (num1 > num2 && num1 > num3)
            {
                Console.WriteLine("Seu maior número é: " + num1);
            }

            else if (num2 > num1 && num2 > num3)
            {
                Console.WriteLine("Seu maior número é: " + num2);
            }

            else 
            {
                Console.WriteLine("Seu maior número é: " + num3);
            }

            Console.ReadKey();
        }
    }
}
