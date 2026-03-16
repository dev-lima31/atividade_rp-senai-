using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao4
{
    public class Arqueiro : Personagem
    {
        public override void Atacar()
        {
            Console.WriteLine("O arqueiro dispara uma saraivada de flechas");
        }
    }
}