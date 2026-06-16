using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Get_Set.models
{
   
public class Livro
{
    public string Titulo { get; set; }= string.Empty;

    public string Autor { get; set; }= string.Empty;

    public int NumeroPaginas { get; set; }
}
}