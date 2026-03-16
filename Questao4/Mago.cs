using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao4
{
    public class Mago : Personagem
    {
        public override void Atacar()
        {
            Console.WriteLine("O mago lança sua bola de fogo");
        }
    }
}