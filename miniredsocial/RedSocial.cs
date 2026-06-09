using System;
using System.Collections.Generic;

namespace MiniRedSocial
{
    public class RedSocial
    {
        
        private List<string> personas = new List<string>();
        private bool[,] red = new bool[50, 50];

        private int BuscarIndice(string nombre)
        {
            for (int i = 0; i < personas.Count; i++)
            {
                if (personas[i] == nombre)
                {
                    return i; 
                }
            }
            return -1; 
        }

       
        public void AgregarPersona()
        {
            Console.Write("Ingrese el nombre de la persona: ");
            string nombre = Console.ReadLine();

            
            if (BuscarIndice(nombre) != -1)
            {
                Console.WriteLine("Esta persona ya existe en la lista.");
            }
            else
            {
                personas.Add(nombre);
                Console.WriteLine(nombre + " ha sido agregado exitosamente.");
            }
        }

        
        public void ConectarPersonas()
        {
            Console.Write("Ingrese el primer nombre: ");
            string p1 = Console.ReadLine();
            Console.Write("Ingrese el segundo nombre: ");
            string p2 = Console.ReadLine();

           
            int i1 = BuscarIndice(p1);
            int i2 = BuscarIndice(p2);

            
            if (i1 == -1 || i2 == -1)
            {
                Console.WriteLine("Error: Una o ambas personas no existen en la lista.");
                return;
            }

            
            red[i1, i2] = true;
            red[i2, i1] = true;
            Console.WriteLine("¡Conexion establecida entre " + p1 + " y " + p2 + "!");
        }


        public void ValidarAmigos()
        {
            Console.Write("Ingrese el nombre de la primera persona: ");
            string p1 = Console.ReadLine();
            Console.Write("Ingrese el nombre de la segunda persona: ");
            string p2 = Console.ReadLine();

            int i1 = BuscarIndice(p1);
            int i2 = BuscarIndice(p2);

            if (i1 == -1 || i2 == -1)
            {
                Console.WriteLine("Error: Uno o ambos nombres no existen.");
                return;
            }
            Queue<int> cola = new Queue<int>();
            List<int> visitados = new List<int>();

            cola.Enqueue(i1);
            visitados.Add(i1);

            bool estanRelacionados = false;

            while (cola.Count > 0)
            {
                int actual = cola.Dequeue();

                if (actual == i2)
                {
                    estanRelacionados = true;
                    break;
                }
                for (int i = 0; i < personas.Count; i++)
                {
                    if (red[actual, i] == true && !visitados.Contains(i))
                    {
                        visitados.Add(i);
                        cola.Enqueue(i);
                    }
                }
            }

            if (estanRelacionados)
            {
                Console.WriteLine("Resultado: SI, estan relacionados (directamente o por amigos en común).");
            }
            else
            {
                Console.WriteLine("Resultado: NO, no tienen ninguna relacion en la red.");
            }
        }
    }
}