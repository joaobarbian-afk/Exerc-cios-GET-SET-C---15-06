using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Temperatura
    {
        public double Celsius { get; set; }

        public double Fahrenheit()
        {
            return (Celsius * 9 / 5) + 32;
        }
    }

}