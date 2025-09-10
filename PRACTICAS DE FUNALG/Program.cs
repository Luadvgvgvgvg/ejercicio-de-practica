using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_FUNALG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Elabore un programa que calcule el IMC (índice de masa corporal) dados
             el peso y la altura y determine si es o no óptimo para su salud; según la
             interpretación del IMC es óptimo si se encuentra entre 20 y 25.
             */

            float peso, altura, imc ;
             

                Console.Write("Ingrese su peso en kilogramos: ");

                peso = float.Parse(Console.ReadLine());

                Console.Write("Ingrese su altura en metros: ");


                altura = float.Parse(Console.ReadLine());

                imc = peso / (altura * altura); 

                

            if (imc >= 20 && imc <= 25)
            {
                Console.WriteLine(" Su IMC es óptimo para su salud.");
            }
            else if (imc < 19)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" DESNUTRICION");
            }

            else if (imc >= 19 && imc < 26)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" NORMAL");
            }

            else if (imc >= 26 && imc >= 30) {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" GORDO PANSÓN");
            
            }

            else
            {
                Console.WriteLine("BAJO+");
            }

            Console.WriteLine($" Tu imc es de {imc}");

                    Console.ReadKey();
            
        }
    }
}
