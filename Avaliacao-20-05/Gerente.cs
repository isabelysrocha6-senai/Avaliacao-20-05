using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Gerente : Funcionario
    {
        public decimal SalarioBonus { get; set; }

        public override void SomarBonus()
        {
            SalarioBonus = Salario + (20/100 * Salario);
        }
        public override void Exibir()
        {
            Console.WriteLine($"Gerente: Nome: {Nome}. Salário: {Salario}. Salário com bônus: {SalarioBonus}");
        }
    }
}