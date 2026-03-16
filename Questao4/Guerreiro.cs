using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao4
{
    public class Guerreiro : Personagem
    {
        public override void Atacar()
        {
            Console.WriteLine("O guerreiro brange sua espada");
        }
    }
}