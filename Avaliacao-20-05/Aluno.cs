using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}. Idade: {Idade}. Nota: {Nota}");
        }
    }
}