using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao5
{
    public abstract class Veiculo
    {
        private string Marca;
        private string Modelo;
        private int Ano;
        public void Ligar()
        {

            Console.WriteLine("ligando esse caraio...");
        }
        public void Desligar()
        {

            Console.WriteLine("desligando esse caraio...");
        }
        public abstract void Buzinar();
    }
}