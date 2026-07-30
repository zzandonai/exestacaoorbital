using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class NaveDeCombate : NaveEspacial
    {
        public NaveDeCombate(string nome) : base(nome)
        {
        }
        public override void Decolar()
        {
            Console.WriteLine($"{Nome} realizou uma decolagem brusca");
        }
    }
}
