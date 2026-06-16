using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Imovel
    {
        public string Endereco { get; set; }= string.Empty;

        public double Valor { get; set; }

        public void AplicarDesconto(double porcentagem)
        {
            Valor -= Valor * (porcentagem / 100);
        }
    }
}