using System;
using OperacionesAritmeticas;

namespace Ejercicio_01
{
    class Menu
    {
        //Creamos el método ElijeMenu, que es un método que no tiene parámetros
        //pero que retorna un valor
        public static int ElijeOperacion()
        {
            //Declaramos variables
            int Numero;
            do
            {
                Console.WriteLine(" [1] SUMAR");
                Console.WriteLine(" [2] RESTAR");
                Console.WriteLine(" [3] MULTIPLICAR");
                Console.WriteLine(" [4] DIVIDIR");
                Console.WriteLine(" [5] POTENCIA");
                Console.WriteLine(" [6] FACTORIAL");
                Console.WriteLine(" [7] SALIR");

                Console.Write("Ingresa el número de operación: ");
                Numero = Convert.ToInt32(Console.ReadLine());

                if (Numero < 1 || Numero > 7)
                {
                    Console.WriteLine("Ingresó un número no válido, vuelva a ingresar");
                }
            } while (Numero < 1 || Numero > 7);


            return Numero;
        }

        //Creamos un método para hacer el calculo
        public static void CalculaOperacion(int numero)
        {
            int num1, num2, num3;
            double num4;

            switch (numero)
            {
                case 1:

                    Console.Write("Ingrese el numero 1: ");
                    num1 = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Ingrese el numero 2: ");
                    num2 = Convert.ToInt32(Console.ReadLine());

                    num3 = Operaciones.Sumar(num1, num2);

                    Console.WriteLine("La suma es: " + num3);

                    break;
                case 2:
                    Console.Write("Ingrese el numero 1: ");
                    num1 = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Ingrese el numero 2: ");
                    num2 = Convert.ToInt32(Console.ReadLine());

                    num3 = Operaciones.Restar(num1, num2);

                    Console.WriteLine("La resta es: " + num3);

                    break;

                case 4:
                    Console.Write("Ingrese el numero 1: ");
                    num1 = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Ingrese el numero 2: ");
                    num2 = Convert.ToInt32(Console.ReadLine());

                    num4 = Operaciones.Divide(num1, num2);

                    Console.WriteLine("La division es: " + num4);

                    break;
                case 5:
                    Console.Write("Ingrese el numero 1: ");
                    num1 = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Ingrese el numero 2: ");
                    num2 = Convert.ToInt32(Console.ReadLine());

                    num4 = Operaciones.Potencia(num1, num2);

                    Console.WriteLine("La potencia es: " + num4);

                    break;

            }

        }
    }
}