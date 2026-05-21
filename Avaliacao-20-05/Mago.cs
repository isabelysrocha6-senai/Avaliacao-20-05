using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliacao_20_05
{
    public class Mago : Personagem
    {
        public string Mana { get; set; }

        public void Exibir()
        {
            Console.WriteLine($"Nome: {Nome}. Vida: {Vida}. Ataque: {Ataque}. Mana: {Mana}");
        }
    }
}