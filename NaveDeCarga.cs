using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class NaveDeCarga : NaveEspacial
    {
        public NaveDeCarga(string nome) : base(nome)
        {

        }
        public override void Decolar()
        {
            Console.WriteLine($"{Nome} está decolando lentamente como um Zepelim Estelar");
        }
    }
}
