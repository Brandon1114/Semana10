using System;


namespace OperacionesAritmeticas
{
    public class Operaciones
    {
        //Creamos el método Sumar
        public static int Sumar(int Valor1,int Valor2)
        {
            return (Valor1 + Valor2);
        }

        public static int Restar(int Valor1, int Valor2)
        {
            return (Valor1 - Valor2);
        }

        public static double Multiplicar(int Valor1, int Valor2)
        {
            return (Valor1 * Valor2);
        }

        public static double Divide(int Valor1, int Valor2)
        {
            if (Valor2 == 0) 
            {
                Console.WriteLine("No se puede dividir un número entre 0");
                return 0;
            }
            else
            {
                return(Valor1 / Valor2);
            }
        }

        public static double Potencia(int Valor1, int Valor2)
        {
            int Contador;
            double Acumulador = 1;

            for (Contador = 1; Contador <= Valor2; Contador++) 
            {
                Acumulador = Acumulador * Valor1;
            }
            
            return Acumulador;
        }

        //Ejercicio práctico queda crear el metodo para calcular el factorial de un número
    }
}
