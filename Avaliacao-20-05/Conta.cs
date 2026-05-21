using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public abstract class Conta
{
    public int Numero { get; set; }
    public string Titular { get; set; }
    public decimal Saldo { get; set; }

    public abstract void Depositar(decimal valor);
    public abstract void Sacar(decimal valor);
    public abstract void AplicarRendimentoMensal(decimal taxaRendimento);
    public abstract void ExibirSaldo();
}
}