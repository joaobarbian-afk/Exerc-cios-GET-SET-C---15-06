using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{ public class Funcionario
    {
        public string Nome { get; set; }= string.Empty;


        private double salario;

        public double Salario
        {
            get => salario;
            set
            {
                if (value >= salario)
                    salario = value;
            }
        }
    }
}