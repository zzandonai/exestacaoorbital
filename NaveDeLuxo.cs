using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class NaveDeLuxo : NaveEspacial, ITeletransportavel
    {
        public NaveDeLuxo(string nome) : base(nome)
        {
        }

        public override void Decolar()
        {
            Console.WriteLine($"{Nome} decolou com luzes e música");
        }

        public void Teletransportar(string destino)
        {
            Console.WriteLine($"{Nome} teletransportou para: {destino}"); 
        }
    }
}
