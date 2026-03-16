using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao1
{
    public abstract class Animal
    {
        private string Nome { get; set; }
        private int Idade { get; set; }
        public void Comer()
        {
            Console.WriteLine("Chomp chomp");
        }
        public void Dormir()
        {
            Console.WriteLine("ZZZZZZZZ");
        }
        public abstract void FazerSom();
    }
}