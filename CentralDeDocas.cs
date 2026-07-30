using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class CentralDeDocas
    {
        private NaveEspacial nave;

        public CentralDeDocas(NaveEspacial nave)
        {
            this.nave = nave;

        }

        public void AutorizarDecolagem()
        {
            nave.Decolar();
        }
    }
}
