using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class NaveExploradora : NaveEspacial, ITeletransportavel
    {
        public NaveExploradora(string nome) : base(nome)
        {
        }

        public override void Decolar()
        {
            Console.WriteLine($"{Nome} decolou para explorar novos planetas");
        }

        public void Teletransportar(string destino)
        {
            Console.WriteLine($"{Nome} teletransportou para: {destino}");
        }
    }
