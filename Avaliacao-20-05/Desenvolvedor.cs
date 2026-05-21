using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Desenvolvedor : Gerente
    {
        public override void SomarBonus()
        {
            SalarioBonus = Salario + (10/100 * Salario);
        }
        public override void Exibir()
        {
            Console.WriteLine($"Desenvolvedor: Nome: {Nome}. Salário: {Salario}. Salário com bônus: {SalarioBonus}");
        }
    }
}