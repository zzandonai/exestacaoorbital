using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            NaveDeCarga carga = new NaveDeCarga("nave de carga");
            NaveDeCombate combate = new NaveDeCombate("nave de combate");
            NaveDeLuxo luxo = new NaveDeLuxo("nave de luxo");
            NaveExploradora exploradora = new NaveExploradora("nave exploradora");

            carga.Abastecer(50);
            combate.Abastecer(70);
            luxo.Abastecer(100);
            exploradora.Abastecer(80);


            List<NaveEspacial> frota = new List<NaveEspacial>()
            {
                carga, combate, luxo, exploradora
            };

            Console.WriteLine("-decolagens-");

            foreach (var nave in frota)
            {
                nave.Decolar();
            }

            luxo.Teletransportar("Marte");
            exploradora.Teletransportar("Júpiter");

            PainelDeControle painel = new PainelDeControle();
            painel.ExibirStatus(frota);


            Console.WriteLine("-central de docas-");

            CentralDeDocas doca1 = new CentralDeDocas(carga);
            doca1.AutorizarDecolagem();

            CentralDeDocas doca2 = new CentralDeDocas(exploradora);
            doca2.AutorizarDecolagem();
        }
    }
}
