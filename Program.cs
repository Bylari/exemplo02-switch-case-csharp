
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Exemplo_Cores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1º Passo - Declarar as variáveis 
            string cor;

            // 2º Passo - Entrada
            Console.Write("Digite uma cor em inglês: ");
            cor = Console.ReadLine().ToUpper();


            // 3º Passo - Saída 

            switch (cor)
            {
                case "GREEN":
                    Console.Write("A cor digitada em pt-br é: VERDE");
                   
                break;

                case "PURPLE":
                    Console.Write("A cor em pt-br é: ROXO");
                break;

                case "ORANGE":
                    Console.Write("A cor digitada em pt-br é: LARANJA");
                break;

                case "WHITE":
                    Console.Write("A cor em pt-br é: BRANCO");
                break;







            }

        }
    }
}
