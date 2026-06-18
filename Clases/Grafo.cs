using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        public int[,] ma;
        public Vertice Lista = null;

        public Grafo(int cnt)
        {
            ma = new int[cnt, cnt];
            char l = 'A';

            for(int i = 0; i < cnt; i++)
            {
                insertar(l);
                l++;
            }
        }
        public void insertar(char elemento)
        {
            Vertice nuevo = new Vertice();
            nuevo.dato = elemento;
            if(Lista == null)
            {
                Lista = nuevo;
            }
            else
            {
                Vertice temp = Lista;
                while(temp.sig!=null)
                {
                    temp = temp.sig;
                }
                temp.sig = nuevo;
            }
        }
        public void MostrarLista()
        {
            Vertice temp = Lista;
            while (temp != null)
            {
                Console.WriteLine(temp.dato + " --> ");
                temp = temp.sig;
            }
            Console.WriteLine();
        }
        public void LlenarMatriz()
        {
            Vertice fila = Lista;
            for(int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice columna = Lista;
                for(int j = 0; j<ma.GetLength(1); j++)
                {
                    Console.Write($"[{fila.dato}.{columna.dato}]: ");
                    int val = int.Parse(Console.ReadLine());
                    ma[i, j] = val;
                    columna = columna.sig;
                }
                fila = fila.sig;
            }
        }
        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1);)
                {
                    Console.Write(ma[i, j] + "  ");
                }
                Console.WriteLine();
            }
        }
        public void CrearGrafo()
        {
            Vertice fila = Lista;
            for(int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice columna = Lista;
                for(int j = 0; j<ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        fila.aristas.Add(columna);
                    }
                    columna = columna.sig;
                }
                fila = fila.sig;
            }
        }
        public void Recorrer(Vertice actual)
        {
            Console.Clear();
            Console.WriteLine("::::::::::::::Recorrido::::::::::::::");
            Console.WriteLine("Vertice actual: " + actual.dato);
            Console.WriteLine("Vertices adyacentes: ");
            for(int i = 0; i< actual.aristas.Count; i++)
            {
                Console.WriteLine($"{i + 1}-> {actual.aristas[i].dato}");
            }
            Console.WriteLine("0. Salir");
            Console.Write("Ingrese una opcion: ");
            int op = int.Parse(Console.ReadLine());
            if (op == 0) return;

            if(op > 0 && op < actual.aristas.Count())
            {
                Recorrer(actual.aristas[op - 1]);
            }
    }
}}
