using System;


namespace Ejercicios_C_Sharp
{
    public class Num_Pos_Neg
    {

        public static void Run()
        {
            Console.Write("Introduzca un numero :");//Pide al usuario que introduzca un número
            int numero = Convert.ToInt32(Console.ReadLine());//Convierte la entrada del usuario en un número entero y lo almacena en la variable numero
                                                             //Comprueba si el número es positivo con el método > 0 llamada(mayor que 0) lo que hace  es verificar si el número es mayor que 0 y si es menor que 0 es negativo

            if (numero >= 0)
            {
                if (numero == 0)
                {
                    Console.WriteLine("El numero es Cero");
                }
                else
                {
                    Console.WriteLine("El numero es Positivo");
                }

            }

               
        
             else
            {
                Console.WriteLine("El numero es Negativo");
 
            }
        }
    }
}
    

