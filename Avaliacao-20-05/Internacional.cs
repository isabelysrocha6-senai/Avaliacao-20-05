using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Internacional : Pedido
    {
        public void CalcularEntrega()
        {
            Console.WriteLine("O valor da entrega de pedidos internacionais é: R$50,00");
        }
    }
}