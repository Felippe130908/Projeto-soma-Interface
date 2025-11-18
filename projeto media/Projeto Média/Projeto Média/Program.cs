using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Média
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1º passo - declarar as variaveis
            string nomeAluno;
            float nota01, nota02, nota03, media;

            //2º passo - entrada de dados
            Console.WriteLine("Seja bem-vindo ao Boletim Virtual");

            Console.Write("Digite o nome do aluno: ");
            nomeAluno = Console.ReadLine();

            Console.WriteLine("Digite sua primeira Nota: ");
            nota01 = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite sua segunda Nota: ");
            nota02 = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite sua terceira Nota: ");
            nota03 = float.Parse(Console.ReadLine());

            //3º passo - processamento
            media = (nota01 + nota02 + nota03) / 3;

            //4º passo - saida de dados
            Console.WriteLine("Aluno: " + nomeAluno);
            Console.WriteLine("Média: " + media);

            if (media >= 5)
            {
                Console.WriteLine("Você foi aprovado! Parabéns vacilão, fez mais que a obrigação");
            }

            else if (media >= 3 && media <= 4) 
            {
                Console.WriteLine("Você está de recuperação. Estudar mais na próxima vacilão");
            }

            else
            {
                Console.WriteLine("Você foi reporvado. Muito vacilão, estudar mais ano que vem!!");
            }

            Console.ReadKey();
        }
    }
}
