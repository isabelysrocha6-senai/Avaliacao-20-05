using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Professor : Pessoa
    {
        public decimal Salario { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}. Idade: {Idade}. Salario: {Salario}. Cargo: Professor");
        }
    }
}