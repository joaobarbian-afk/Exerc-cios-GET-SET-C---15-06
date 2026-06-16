using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{

    public class Carro
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;

        private int ano;

        public int Ano
        {
            get => ano;
            set
            {
                if (value >= 1886)
                    ano = value;
            }
        }
    }
}