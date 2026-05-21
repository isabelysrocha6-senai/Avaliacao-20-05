using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Pedido
    {
        public decimal ValorTotal { get; set; }

        public void CalcularEntrega()
        {
            Console.WriteLine("O valor da entrega de pedidos normais é: R$10,00");
        }
    }
}