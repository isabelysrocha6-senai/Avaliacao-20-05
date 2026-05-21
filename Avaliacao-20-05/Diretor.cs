using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Diretor : Professor
    {
        public void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}. Idade: {Idade}. Salario: {Salario}. Cargo: Diretor");
        }
    }
}