using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class PainelDeControle
    {
        public void ExibirStatus(List <NaveEspacial> frota)
        {
            Console.WriteLine("-status da frota-");

            foreach (var nave in frota)
            {
                Console.WriteLine($"{nave.Nome} - Combustível: {nave.NivelCombustivel()}");
            }


        }
    }
}
