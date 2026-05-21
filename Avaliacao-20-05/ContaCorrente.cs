using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class ContaCorrente : Conta
    {
        public const decimal TaxaPercentual = 0.02M;
        public override void Depositar(decimal valor)
        {
            Saldo += valor;
        }
        public override void Sacar(decimal valor)
        {
            decimal valorTaxa = valor * TaxaPercentual;
            decimal totalDebito = valor + valorTaxa;

            if (Saldo >= totalDebito)
            {
                Saldo -= totalDebito;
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
        public override void AplicarRendimentoMensal(decimal taxaRendimento)
        {}
    }
}