using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class ContaPoupanca : Conta
    {
        
        public override void Depositar(decimal valor)
        {
            Saldo += valor;
        }

        public override void AplicarRendimentoMensal(decimal taxaRendimento)
        {
            if (taxaRendimento > 0)
            {
            Saldo += Saldo * taxaRendimento;
            }
        }

        public override void Sacar(decimal valor)
        {
            if (Saldo >= valor)
            {
                Saldo -= valor;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente.");
            }
        }
        public override void ExibirSaldo()
        {
            Console.WriteLine($"Saldo da conta: {Saldo:C}");
        }
    }
}