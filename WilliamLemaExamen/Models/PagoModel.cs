using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WilliamLemaExamen.Models
{
    public class PagoModel
    {
        public const decimal CostoUPS = 300m;


        public decimal MontoInicial => Math.Round(CostoUPS * 0.15m, 2); // 45.00


        public decimal CuotaMensual => Math.Round(((CostoUPS - MontoInicial) / 3m) + (CostoUPS * 0.05m), 2);

        public decimal PagoTotal => Math.Round(MontoInicial + (CuotaMensual * 3m), 2); // 345.00
    }
}
