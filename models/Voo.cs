using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Voo
    {
        public string NumeroVoo { get; set; } = string.Empty;

        private string origem = string.Empty;
        private string destino = string.Empty;

        public string Origem
        {
            get => origem;
            set
            {
                if (value != destino)
                    origem = value;
            }
        }

        public string Destino
        {
            get => destino;
            set
            {
                if (value != origem)
                    destino = value;
            }
        }
    }
}