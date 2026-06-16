using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Paciente
    {
        public string Nome { get; set; }= string.Empty;


        private double peso;

        public double Peso
        {
            get => peso;
            set
            {
                if (value > 0)
                    peso = value;
            }
        }
    }
}