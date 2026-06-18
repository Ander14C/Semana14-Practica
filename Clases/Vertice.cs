using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Vertice
    {
        public char dato;
        public Vertice sig;
        public List<Vertice> aristas = new List<Vertice>();
    }
}
