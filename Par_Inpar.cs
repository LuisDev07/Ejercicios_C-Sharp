using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEjercicios_C_Sharp
{
    public static class Par_Inpar
    {
        public static void Run()
        {
            Console.Write("Introduzca un numero :");//Pide al usuario que introduzca un número
            int num = Convert.ToInt32(Console.ReadLine());//Convierte la entrada del usuario en un número entero y lo almacena en la variable num
            if (num % 2 == 0) //Comprueba si el número es par con el método % 2 == 0   llamada(NODULO) lo que hace internamete es 
                              //ejemplo el numero ingresado es 8 
            /*División entera: 8 / 2 = 4
            Multiplicación: 4 × 2 = 8
            Resta: 8 − 8 = 0 → residuo 0 si el residuo es 0 el numero es par si no es impar
            */
            {
                Console.WriteLine("El numero Ingresado es ---> Par");
            }
            else
            {
                Console.WriteLine("El numero Ingresado es ---> Impar");
            }



        }
    }
}
