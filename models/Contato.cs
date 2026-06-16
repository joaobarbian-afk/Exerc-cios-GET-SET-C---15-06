using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
    public class Contato
    {
        public string Nome { get; set; } = string.Empty;

        public string Telefone { get; set; } = string.Empty;

    }

    public class Agenda
    {
        public Contato Contato { get; set; } = new Contato();
    }
}