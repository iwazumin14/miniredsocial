using System;

namespace MiniRedSocial
{
    class Program
    {
        static void Main(string[] args)
        {
          
            RedSocial miRed = new RedSocial();
            int opcion = 0;

            while (opcion != 4)
            {
           
                Console.WriteLine("\n* Menu:");
                Console.WriteLine("* 1-Agrega Persona (agregar a la lista)");
                Console.WriteLine("* 2-Conecta Personas (pide 2 nombres y conecta esas personas mediante la red)");
                Console.WriteLine("* 3-Son_amigos? (pide 2 nombres e indica si estan relacionados, es decir que si un amigo de un amigo los conoce)");
                Console.WriteLine("* 4-Fin");
                Console.Write("Seleccione una opcion: ");

                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1:
                        miRed.AgregarPersona();
                        break;
                    case 2:
                        miRed.ConectarPersonas();
                        break;
                    case 3:
                        miRed.ValidarAmigos();
                        break;
                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida. Intente de nuevo.");
                        break;
                }
            }
        }
    }
}