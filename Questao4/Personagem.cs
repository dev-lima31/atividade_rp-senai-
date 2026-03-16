using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao4
{
    public abstract class Personagem
    {
        private string? Nome;
        private int? Vida;
        public abstract void Atacar();
        public void Defender()
        {
            Console.WriteLine("Defendendo ataque");
        }
    }
}