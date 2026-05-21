using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public abstract class Funcionario
    {
        public string Nome { get; set; }
        public decimal Salario { get; set; }
        public abstract void SomarBonus();
        public abstract void Exibir();
    }
}