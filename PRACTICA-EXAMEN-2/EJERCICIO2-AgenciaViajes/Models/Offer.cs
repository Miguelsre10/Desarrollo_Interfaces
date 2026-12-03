using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIO2_AgenciaViajes.Models
{
    public class Offer
    {
        public string Destiny { get; set; } = "";
        public int Price { get; set; }
        public int Days { get; set; }
        public string Image { get; set; } = "";

        public double DailyPrice => (double)Price / Days;

    }
}
