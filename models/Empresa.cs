using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{

    public class Empresa
    {
        public string Nome { get; set; }= string.Empty;


        private List<Funcionario> funcionarios = new();

        public void AdicionarFuncionario(Funcionario funcionario)
        {
            funcionarios.Add(funcionario);
        }

        public double FolhaPagamento
        {
            get
            {
                return funcionarios.Sum(f => f.Salario);
            }
        }
    }
}