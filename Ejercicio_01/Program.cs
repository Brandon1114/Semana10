using System;
//Llamamos a la biblioteca creada
using OperacionesAritmeticas;

namespace Ejercicio_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Operacion;

            Console.WriteLine("------------EJERCICIO TIPO EXAMEN------------");

            //Método que llama a la clase Menu y al método ElijeOperacion()
            Operacion = Menu.ElijeOperacion();

            Menu.CalculaOperacion(Operacion);
        }


        //Dentro de la class Program hemos creado todos los metodos

    }
}
