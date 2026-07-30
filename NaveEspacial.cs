using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public abstract class NaveEspacial
    {
        public string Nome {  get; set; }
        private int combustivel;

        public NaveEspacial(string nome)
        {
            Nome = nome;
            combustivel = 0;
        }

        public virtual void Abastecer(int litros)
        {
            if (litros <= 0) 
                throw new ArgumentException("quantidade inválida")

            combustivel += litros;

            if (combustivel > 100)
                combustivel = 100;
        }

        public int NivelCombustivel()
        {
            return combustivel;
        }

        public abstract void Decolar();
    }
}
