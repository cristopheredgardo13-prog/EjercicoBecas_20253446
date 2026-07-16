using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicoBecas_20253446
{
    internal class TipoBeca
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public override string ToString()
        {
            return Texto;
        }
    }

}
