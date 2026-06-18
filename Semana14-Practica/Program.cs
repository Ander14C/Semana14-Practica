using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Semana14_Practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo g = new Grafo(6);
            g.MostrarLista();
            g.LlenarMatriz();
            g.MostrarMatriz();
            Console.ReadKey();
            g.CrearGrafo();
            g.Recorrer(g.Lista);
        }
    }
}
